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
    [SettingsUIGroupOrder(kGrowthGroup, kHotkeyGroup, kPanelGroup, kZonesGroup)]
    [SettingsUIShowGroupName(kGrowthGroup, kHotkeyGroup, kPanelGroup, kZonesGroup)]
    [SettingsUIKeyboardAction(kTogglePanelAction, ActionType.Button, usages: new[] { Usages.kDefaultUsage, Usages.kToolUsage })]
    public class RealZoningSettings : ModSetting
    {
        public const string kSection = "Main";
        public const string kZonesGroup = "Zones";
        public const string kGrowthGroup = "Growth";
        public const string kHotkeyGroup = "Hotkey";
        public const string kPanelGroup = "Panel";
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
        [SettingsUISlider(min = 0, max = 100, step = 1, unit = Game.UI.Unit.kPercentage, scalarMultiplier = 100)]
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

        /// <summary>Building pictures in the zone panel's building list.</summary>
        [SettingsUISection(kSection, kPanelGroup)]
        public bool PanelPictures { get; set; } = true;

        /// <summary>The game's tooltips in the building list (its filters and the rows' theme icons).</summary>
        [SettingsUISection(kSection, kPanelGroup)]
        public bool ListTooltips { get; set; } = true;

        public bool VarietyOff() => !Variety;

        /// <summary>The Growth options in one line, for the log.</summary>
        public string Describe() =>
            $"minimum demand {MinDemand * 100f:0}%, mix similar designs {(Variety ? "on" : "off")}, mix range {VarietyBand * 100f:0}%, fair lot depth {(FairDepth ? "on" : "off")}, prefer same design {(PreferSameDesign ? "on" : "off")}; zone panel: building pictures {(PanelPictures ? "on" : "off")}, list tooltips {(ListTooltips ? "on" : "off")}";

#if RZBT_DEV
        public override void Apply()
        {
            base.Apply();
            Mod.log.Info($"Options: {Describe()}.");
        }
#endif

        public bool NoCityOpen() => GameManager.instance == null || !GameManager.instance.gameMode.IsGame();

        public override void SetDefaults()
        {
            MinDemand = kDefaultMinDemand;
            Variety = true;
            VarietyBand = kDefaultVarietyBand;
            FairDepth = true;
            PreferSameDesign = true;
            PanelPictures = true;
            ListTooltips = true;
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
                { m_Setting.GetOptionGroupLocaleID(RealZoningSettings.kZonesGroup), "Uninstall" },
                { m_Setting.GetOptionGroupLocaleID(RealZoningSettings.kHotkeyGroup), "Keyboard shortcut" },
                { m_Setting.GetOptionGroupLocaleID(RealZoningSettings.kPanelGroup), "Zone panel" },
                { m_Setting.GetOptionLabelLocaleID(nameof(RealZoningSettings.PanelPictures)), "Building pictures in the zone panel" },
                { m_Setting.GetOptionDescLocaleID(nameof(RealZoningSettings.PanelPictures)), "Show a picture of each building in the zone panel's building list." },
                { m_Setting.GetOptionLabelLocaleID(nameof(RealZoningSettings.ListTooltips)), "Tooltips in the building list" },
                { m_Setting.GetOptionDescLocaleID(nameof(RealZoningSettings.ListTooltips)), "Show tooltips on the building list's filters and theme icons." },
                { m_Setting.GetOptionLabelLocaleID(nameof(RealZoningSettings.PrepareUninstall)), "Prepare for uninstall" },
                { m_Setting.GetOptionDescLocaleID(nameof(RealZoningSettings.PrepareUninstall)), "Turns this city's custom zones into game zones, so it loads safely without the mod. Do this in each city before uninstalling." },
                { m_Setting.GetOptionWarningLocaleID(nameof(RealZoningSettings.PrepareUninstall)), "Turn every custom zone in this city into game zones? Each building keeps its own game zone, and empty lots get the custom zone's base zone. Save the city afterwards." },
                { m_Setting.GetOptionLabelLocaleID(nameof(RealZoningSettings.MinDemand)), "Minimum demand" },
                { m_Setting.GetOptionDescLocaleID(nameof(RealZoningSettings.MinDemand)), "Custom zones only build a type of building while its demand bar is at least this high. Also applies with fast spawn on. Vanilla: 0%. Recommended: 10%." },
                { m_Setting.GetOptionGroupLocaleID(RealZoningSettings.kGrowthGroup), "Growth in custom zones" },
                { m_Setting.GetOptionLabelLocaleID(nameof(RealZoningSettings.Variety)), "Mix designs" },
                { m_Setting.GetOptionDescLocaleID(nameof(RealZoningSettings.Variety)), "Randomize how each lot picks from the buildings that fit it well, instead of always the single best fit, so buildings repeat less. Vanilla: off. Recommended: on." },
                { m_Setting.GetOptionLabelLocaleID(nameof(RealZoningSettings.VarietyBand)), "Mix range" },
                { m_Setting.GetOptionDescLocaleID(nameof(RealZoningSettings.VarietyBand)), "Modify how close to the best a design must score to be chosen. Higher means more variety but more empty space behind buildings. Corner buildings stay on corners. Vanilla: 0%. Recommended: 10%." },
                { m_Setting.GetOptionLabelLocaleID(nameof(RealZoningSettings.FairDepth)), "Fair lot depth" },
                { m_Setting.GetOptionDescLocaleID(nameof(RealZoningSettings.FairDepth)), "Fixes a game quirk that passes over buildings exactly one cell shallower than their lot. Vanilla: off. Recommended: on." },
                { m_Setting.GetOptionLabelLocaleID(nameof(RealZoningSettings.PreferSameDesign)), "Prefer same design on level-up" },
                { m_Setting.GetOptionDescLocaleID(nameof(RealZoningSettings.PreferSameDesign)), "When a building levels up, grow the next level of its own design if the zone allows it." },
                { m_Setting.GetOptionLabelLocaleID(nameof(RealZoningSettings.TogglePanelBinding)), "Open or close the zone panel" },
                { m_Setting.GetOptionDescLocaleID(nameof(RealZoningSettings.TogglePanelBinding)), "Clear it to turn the shortcut off." },
                { m_Setting.GetBindingKeyLocaleID(RealZoningSettings.kTogglePanelAction), "Open or close the zone panel" },
                { m_Setting.GetBindingMapLocaleID(), "Real Zoning & Building Themes" },
                { m_Setting.GetOptionLabelLocaleID(nameof(RealZoningSettings.ResetHotkey)), "Reset shortcut" },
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
