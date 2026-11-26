using System.Collections.Generic;
using Colossal;
using Colossal.IO.AssetDatabase;
using Game;
using Game.Input;
using Game.Modding;
using Game.SceneFlow;
using Game.Settings;
using RealZoningBuildingThemes.Zones;
using Unity.Entities;

namespace RealZoningBuildingThemes
{
    [FileLocation(nameof(RealZoningBuildingThemes))]
    [SettingsUIGroupOrder(kZonesGroup, kGrowthGroup, kHotkeyGroup)]
    [SettingsUIShowGroupName(kZonesGroup, kGrowthGroup, kHotkeyGroup)]
    [SettingsUIKeyboardAction(kTogglePanelAction, ActionType.Button, usages: new[] { Usages.kDefaultUsage, Usages.kToolUsage })]
    public class RealZoningSettings : ModSetting
    {
        public const string kSection = "Main";
        public const string kZonesGroup = "Zones";
        public const string kGrowthGroup = "Growth";
        public const string kHotkeyGroup = "Hotkey";
        public const string kTogglePanelAction = "TogglePanel";

        public RealZoningSettings(IMod mod)
            : base(mod)
        {
        }

        /// <summary>
        /// Button: rezones every one of our zones in the open city to game zones, so the city loads
        /// safely without the mod. Asks for confirmation; only available with a city open.
        /// </summary>
        [SettingsUIButton]
        [SettingsUIConfirmation]
        [SettingsUISection(kSection, kZonesGroup)]
        [SettingsUIDisableByCondition(typeof(RealZoningSettings), nameof(NoCityOpen))]
        public bool PrepareUninstall
        {
            set
            {
                World.DefaultGameObjectInjectionWorld?.GetExistingSystemManaged<Systems.ZonePanelUISystem>()?.PrepareUninstall();
            }
        }

        /// <summary>
        /// Buildings grow in custom zones only while the demand bar of their type (residential
        /// low, medium or high, commercial, industrial or office) is at least this high, in
        /// percent. The game's own zones are not affected. 0 = the game's rule (above zero).
        /// </summary>
        /// <remarks>Stored as a fraction (0.1 = 10%), shown in percent, as the game's own percentage sliders do.</remarks>
        [SettingsUISlider(min = 0, max = 50, step = 1, unit = Game.UI.Unit.kPercentage, scalarMultiplier = 100)]
        [SettingsUISection(kSection, kGrowthGroup)]
        public float MinDemand { get; set; } = kDefaultMinDemand;

        public const float kDefaultMinDemand = 0.1f;

        /// <summary>
        /// Mix similar designs: each lot in a custom zone grows a design drawn at random from
        /// those scoring within <see cref="VarietyBand"/> of the best of their home zone, instead
        /// of always the best (the game's way, which repeats a few designs).
        /// </summary>
        [SettingsUISection(kSection, kGrowthGroup)]
        public bool Variety { get; set; } = true;

        /// <summary>
        /// How far below the best a design may score and still be drawn, in percent. Above 50%
        /// it also widens the draw between home zones; at 100% every design that fits the lot
        /// has the same chance, whatever its score.
        /// </summary>
        [SettingsUISlider(min = 1, max = 100, step = 1, unit = Game.UI.Unit.kPercentage, scalarMultiplier = 100)]
        [SettingsUISection(kSection, kGrowthGroup)]
        [SettingsUIDisableByCondition(typeof(RealZoningSettings), nameof(VarietyOff))]
        public float VarietyBand { get; set; } = kDefaultVarietyBand;

        public const float kDefaultVarietyBand = 0.1f;

        /// <summary>
        /// Fair lot depth: a design one cell shallower than its lot gets credit for the cell
        /// behind it, like any other spare depth. The game gives none.
        /// </summary>
        [SettingsUISection(kSection, kGrowthGroup)]
        public bool FairDepth { get; set; } = true;

        /// <summary>On level-up in a custom zone, prefer the next level of the building's own design.</summary>
        [SettingsUISection(kSection, kGrowthGroup)]
        public bool PreferSameDesign { get; set; } = true;

        /// <summary>Keyboard shortcut that opens and closes the zone panel (Shift+Z by default; can be cleared).</summary>
        [SettingsUIKeyboardBinding(BindingKeyboard.Z, kTogglePanelAction, shift: true)]
        [SettingsUISection(kSection, kHotkeyGroup)]
        public ProxyBinding TogglePanelBinding { get; set; }

        /// <summary>Button: puts the shortcut back to Shift+Z.</summary>
        [SettingsUIButton]
        [SettingsUISection(kSection, kHotkeyGroup)]
        public bool ResetHotkey
        {
            set
            {
                ResetKeyBindings();
            }
        }

        public bool VarietyOff() => !Variety;

        /// <summary>The Growth options in one line, for the log.</summary>
        public string Describe() =>
            $"minimum demand {MinDemand * 100f:0}%, mix similar designs {(Variety ? "on" : "off")}, mix range {VarietyBand * 100f:0}%, fair lot depth {(FairDepth ? "on" : "off")}, prefer same design {(PreferSameDesign ? "on" : "off")}";

        public override void Apply()
        {
            base.Apply();
            Mod.log.Info($"Options: {Describe()}.");
        }

        public bool NoCityOpen() => GameManager.instance == null || !GameManager.instance.gameMode.IsGame();

        public override void SetDefaults()
        {
            MinDemand = kDefaultMinDemand;
            Variety = true;
            VarietyBand = kDefaultVarietyBand;
            FairDepth = true;
            PreferSameDesign = true;
        }
    }

    public class LocaleEN : IDictionarySource
    {
        private readonly RealZoningSettings m_Setting;

        public LocaleEN(RealZoningSettings setting)
        {
            m_Setting = setting;
        }

        public IEnumerable<KeyValuePair<string, string>> ReadEntries(IList<IDictionaryEntryError> errors, Dictionary<string, int> indexCounts)
        {
            var entries = new Dictionary<string, string>
            {
                { m_Setting.GetSettingsLocaleID(), "Real Zoning & Building Themes" },
                { m_Setting.GetOptionTabLocaleID(RealZoningSettings.kSection), "Main" },
                { m_Setting.GetOptionGroupLocaleID(RealZoningSettings.kZonesGroup), "Zones" },
                { m_Setting.GetOptionGroupLocaleID(RealZoningSettings.kHotkeyGroup), "Hotkey" },
                { m_Setting.GetOptionLabelLocaleID(nameof(RealZoningSettings.PrepareUninstall)), "Prepare for uninstall" },
                { m_Setting.GetOptionDescLocaleID(nameof(RealZoningSettings.PrepareUninstall)), "Makes this city safe to load without the mod" },
                { m_Setting.GetOptionWarningLocaleID(nameof(RealZoningSettings.PrepareUninstall)), "Rezone every custom zone in this city to the game's zones? Buildings keep their own game zone under them; empty lots get each zone's base zone. Then save the city. Do this in each city before uninstalling the mod." },
                { m_Setting.GetOptionLabelLocaleID(nameof(RealZoningSettings.MinDemand)), "Minimum demand" },
                { m_Setting.GetOptionDescLocaleID(nameof(RealZoningSettings.MinDemand)), "Buildings grow in custom zones only while the demand bar of their type is at least this high: residential low, medium or high, commercial, industrial or office. The game's own zones are not affected. Set to 0 for the game's rule (any demand above zero)." },
                { m_Setting.GetOptionGroupLocaleID(RealZoningSettings.kGrowthGroup), "Growth in custom zones" },
                { m_Setting.GetOptionLabelLocaleID(nameof(RealZoningSettings.Variety)), "Mix similar designs" },
                { m_Setting.GetOptionDescLocaleID(nameof(RealZoningSettings.Variety)), "Each lot grows a design drawn at random from those scoring close to the best, instead of always the best one (the game's way, which repeats a few designs)." },
                { m_Setting.GetOptionLabelLocaleID(nameof(RealZoningSettings.VarietyBand)), "Mix range" },
                { m_Setting.GetOptionDescLocaleID(nameof(RealZoningSettings.VarietyBand)), "How close to the best a design must score to be drawn. Wider mixes more designs, including ones that fit the lot less well. At 100%, every design that fits the lot has the same chance, whatever its score." },
                { m_Setting.GetOptionLabelLocaleID(nameof(RealZoningSettings.FairDepth)), "Fair lot depth" },
                { m_Setting.GetOptionDescLocaleID(nameof(RealZoningSettings.FairDepth)), "Fixes one quirk in the game's lot scoring: a design exactly one cell shallower than its lot gets no credit for that last cell, so it ranks below shallower designs (on 6-deep lots, 5-deep designs score below 4-deep ones). With this on, that cell counts like any other. All other designs are scored as in the game." },
                { m_Setting.GetOptionLabelLocaleID(nameof(RealZoningSettings.PreferSameDesign)), "Prefer same design on level-up" },
                { m_Setting.GetOptionDescLocaleID(nameof(RealZoningSettings.PreferSameDesign)), "When a building levels up, grow the next level of its own design if the zone allows it." },
                { m_Setting.GetOptionLabelLocaleID(nameof(RealZoningSettings.TogglePanelBinding)), "Open or close the zone panel" },
                { m_Setting.GetOptionDescLocaleID(nameof(RealZoningSettings.TogglePanelBinding)), "Keyboard shortcut for the zone panel. Clear it to turn the shortcut off." },
                { m_Setting.GetBindingKeyLocaleID(RealZoningSettings.kTogglePanelAction), "Open or close the zone panel" },
                { m_Setting.GetBindingMapLocaleID(), "Real Zoning & Building Themes" },
                { m_Setting.GetOptionLabelLocaleID(nameof(RealZoningSettings.ResetHotkey)), "Reset hotkey" },
                { m_Setting.GetOptionDescLocaleID(nameof(RealZoningSettings.ResetHotkey)), "Sets the shortcut back to Shift+Z." },

                // Toolbar tabs (UIAssetCategoryPrefab) use the SubServices / SUB_SERVICE keys.
                { $"SubServices.NAME[{ZoneSetupSystem.CategoryName}]", "Real Zoning" },
                { $"Assets.SUB_SERVICE_DESCRIPTION[{ZoneSetupSystem.CategoryName}]", "Custom zones from Real Zoning & Building Themes. Each grows only the buildings chosen for it." },
            };

            // Zone names and descriptions from the zone library.
            foreach (ZoneDefinition zone in ZoneLibrary.Current.Zones)
            {
                entries[$"Assets.NAME[{zone.PrefabName}]"] = zone.Name;
                entries[$"Assets.DESCRIPTION[{zone.PrefabName}]"] = "Real Zoning & Building Themes zone. Grows only the buildings its rules allow.";
            }

            return entries;
        }

        public void Unload()
        {
        }
    }
}
