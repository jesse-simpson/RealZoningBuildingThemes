# Real Zoning & Building Themes

A Cities: Skylines II mod in the spirit of Building Themes from the original Cities: Skylines. Create zones with custom rules, choose exactly which buildings grow in each, and paint them with normal zoning tools.

Tired of micromanaging 20 different zone types or plopping buildings by hand to get a range of buildings and realistic cities? Want to allow both residential and commercial buildings in the same zone? Want to finely control building heights? Then this mod is for you. It adds the ability to easily zone for any available building using a set of basic zoning rules, and then customize the buildings chosen to your heart's content.

## Features

- **Custom zones**: each zone is based on a game zone (its demand, services and toolbar icon) and can be customized however you would like.
- **Zoning rules**: restrict what grows by its use, theme or region pack, height, residential density, lot width and depth, side and front setbacks, and parking.
- **Per-building control**: include or exclude any building by hand, with thumbnails and filters, including a filter by asset pack.
- **Growth options**: in Options, set a minimum demand for custom zones to grow, mix designs so the same buildings repeat less, and fix the game passing over buildings one cell shallower than their lot.
- **All sources**: vanilla, DLC, region packs and custom assets are all supported. Custom assets are grouped by the asset pack they came from.
- **Saves that survive without the mod**: every save, autosaves included, is written with game zones in place of custom zones, so a city loads safely even if the mod is removed, broken by a game update, or no longer maintained. Your custom zones come back on load while the mod is installed.
- **Safe retirement and uninstall**: retiring a custom zone rezones it back to game zones in the open city, with each building returned to its own game zone and empty lots given the zone's base zone. Retired zones can be restored or deleted. "Prepare for uninstall" (in Options) does this for every custom zone in a city, to make the change permanent.
- **Translations**: 12 languages, machine translated; corrections welcome.

## Use

1. Open the panel with the zoning button in the top-left toolbar, or press Shift+Z (rebindable in Options).
2. Create a zone, set its rules, review the buildings, and Apply.
3. Paint the zone from the "Real Zoning" tab of the zoning toolbar.

Zones are saved in `ModsData\RealZoningBuildingThemes\zones.json` and shared by all your cities. Where you paint them is saved with each city.

New installs start with seven ready-made zones (Residential Low, Rowhomes, Residential Medium, Mixed Use, Commercial Low, Commercial/Office High, Industrial/Office Low) to edit or build on.

## Requirements

- **Unified Icon Library**: required for the zone type icons.

## Compatibility

- **Plop the Growables**: supported. Its plopped buildings are left alone, and its despawn setting is honored.
- **Placemaker**: supported. Buildings that Outgrow joins and bends count as the design they were made from, so they stay in custom zones that allow that design.
- **Zone Organizer**: supported. Custom zones stay in a separate tab.
- **Platter**: mostly works. Custom zones can be painted on parcels created by Platter and the appropriate buildings will grow; however, Platter's building counts will show 0 for each configuration.
- **Zoning ByLaw Builder**: not compatible. Both mods replace how zones grow buildings, so use one or the other.

## Uninstalling

Cities saved with version 1.0.2 or later load safely without the mod: custom-zoned areas come back as game zones, with every building on its own game zone, so nothing is demolished. Empty lots there grow buildings of the zone's base zone. Saving the city without the mod makes that permanent; with the mod installed again before that, the custom zones come back.

Cities last saved with an earlier version are not protected until they are saved once with 1.0.2 or later. To make a city's game zones permanent while the mod is installed, go to Options > Real Zoning & Building Themes > Uninstall and press **Prepare for uninstall**, then save.

Deleting a zone hides it but keeps it registered, so other cities that use it still load safely.

## How it works

This section is for modders and the curious. In the base game, every growable building belongs to one "home" zone (for example, "EU Residential Medium"), and the game only grows, keeps and levels up a building on cells of its home zone. The mod adds zones that can hold buildings from many home zones, so it has to step in at each of those points.

**Zones.** Each zone in `zones.json` becomes a real game zone prefab named `RZBT_<id>`. It is created when the mod loads, so the game indexes it alongside its own zones, and it copies the settings of its base game zone (area type, demand and services). Zones created in the panel during a game are created the same way and unlocked on the spot. Painted cells are saved with the city like any other zone.

**Building index and rules.** When a city loads, every growable building prefab (each level of each design) is indexed once. For each one the mod records:
- use and theme, from its home zone;
- lot width and depth;
- height, from its model;
- side setback on the narrower side, and front setback from the lot's front edge to the closest part of the building (porches and awnings count), from its mesh bounds;
- whether it has parking on the lot (garages, parking spaces or parking lanes).

A zone's rules filter on these facts, and a building must pass every rule that is set. Hand-picked exclusions always win, and hand-picked inclusions skip the rules. Signature buildings never grow from zones. The result is each zone's allow-list. Custom assets are matched by the pack or source they came from rather than by the vanilla theme they were made for, so subscribing to a new asset never changes an existing zone.

**Growth.** The game's zone spawner only offers buildings whose home zone matches the cell, so on its own it would grow nothing in a custom zone. The mod replaces it with a spawner that runs at the same pace:
- Game zones are evaluated by the game's own job, unchanged.
- Custom zones draw level 1 candidates from their allow-list. Each candidate is scored by the rules of its own home zone (demand, land value, pollution and milestones) and competes in the game's normal queues.

This is what lets one zone mix themes, densities, and uses such as residential and commercial. Residential candidates of different densities are ranked on the custom zone's own density demand, so a house and a row house compete on fit and location.

Within a lot, candidates are grouped by home zone, and every home zone whose best design scores at least half the overall best gets an equal chance at the lot. The Growth options in the mod's Options page apply to every custom zone:
- **Minimum demand** (10% by default): a building grows only while the demand bar of its own type is at least this high (residential low, medium or high, commercial, industrial or office). The bar is read as the game shows it, so a brief spike in demand does not count. At 0 the game's rule applies: any demand above zero. The minimum also applies when the game's fast-spawn debug switch is on. The game's own zones always keep the game's rule.
- **Mix designs** (on) and **Mix range** (10%, from 0 to 100%): the lot grows a design drawn at random from those scoring within the mix range of their home zone's best, instead of always the best (the game's way, which repeats a few designs). Above 50% the range also widens the draw between home zones, and at 100% every design that fits the lot has the same chance, whatever its score. Corners are kept apart at any range: when a design facing the lot's corners exists, only such designs are drawn, so corner buildings stay on corners and mid-block buildings mid-block.
- **Prefer same design on level-up** (on): a building that levels up grows the next level of its own design when the zone allows it.
- **Fair lot depth** (on): the game gives buildings partial credit for empty lot depth behind them, but not when a building is exactly one cell shallower than its lot. A 5-deep building on a 6-deep lot therefore scores lower than a 4-deep one. This setting gives that last cell the same credit as any other. Nothing else changes.

Zoning depth also decides what grows: only about 1 in 8 level 1 designs is 6 cells deep, so zoning 4 or 5 cells deep, or setting a lot depth limit, brings shallower designs into play.

**Keeping buildings.** The game's zone check condemns a grown building whose lot cells are not its home zone, which would include everything grown in a custom zone. The mod replaces that check with one that also accepts custom-zone cells that allow the building. When Plop the Growables is installed, this check runs in place of Plop the Growables' own and follows its despawn setting. A pardon pass stays as a safety net, lifting any such condemnation before the game can demolish the building.

**Level-ups.** The game levels a building up by picking a random next-level design from its home zone. For buildings in custom zones, the mod:
- swaps that choice for one the zone allows, preferring the building's own design at the next level;
- starts a level-up the game missed because only the custom zone had an option;
- cancels the materials request when the zone allows no next level, so the building waits like a top-level building until the rules change.

**Rule changes.** When you Apply new rules, and once each time a city loads, every grown building on a custom zone is checked against the current allow-lists. Any building the zone no longer allows is condemned with the game's usual icon, demolished, and replaced by an allowed building. Plopped and signature buildings are left alone.

**Rezoning.** A save stores which zone prefab each cell had. If that prefab is missing when the city loads, its cells come back unzoned and every building on them is condemned. Retire and Prepare for uninstall avoid this by rewriting the city's custom-zone cells:
- cells under a building take that building's own home zone, so the game's check accepts it and nothing is demolished;
- empty cells take the zone's base zone.

For the same reason, deleted zones stay registered.

**Saves.** Every save is written in that same layout, without changing the city being played. Just before the game writes a save (it does so in its own step, with the simulation stopped), the mod rewrites the custom-zone cells as above, gives the free lots on those blocks the base zone, and pauses level-ups in progress to a design from another game zone, since those would finish on the wrong zone without the mod. A record of what changed is saved as the mod's own save data, which the game skips when the mod is missing. Right after the save is written, everything is put back exactly. On load, the record puts the custom zones and the paused level-ups back, matching zones and designs by name; a cell is only put back if it still holds the game zone the save wrote.

**Panel.** The zone panel is a React module built with the game's UI modding toolchain. It talks to the C# side through bindings in the `rzbt` group. It receives the whole building index, so it can preview rule changes and building counts live before you Apply.

**Fallbacks.** If the replacement spawner or zone check ever throws an error, it switches the game's own system back on and turns itself off.

### Source layout

- `RealZoningBuildingThemes/` holds the project. Inside it:
- `Mod.cs`, `Setting.cs`, `Localization.cs`: entry point, Options page and translations.
- `Zones/`: zone creation (`ZoneSetupSystem`), the building index and rules (`BuildingIndex`, `AllowListSystem`), growth (`RzbtZoneSpawnSystem`), zone check and pardon (`RzbtZoneCheckSystem`, `PardonSystem`), level-ups (`LevelUpSwapSystem`), rule changes (`RemovalSystem`), rezoning (`RezoneSystem`), and the zone library (`ZoneLibrary`).
- `Systems/ZonePanelUISystem.cs`: the panel's bindings.
- `UI/`: the panel (React and TypeScript) and the translation files in `UI/l10n/`.

### Building from source

Requires the Cities: Skylines II modding toolchain. Build the panel with `npm install` and `npm run build` in `RealZoningBuildingThemes\UI\`, then build the project in Visual Studio. The UI is copied into the mod folder on build.

## Credits and license

Code was written by Claude Opus 5.5, with extensive human oversight in every step in the process. Results have been tested on multiple heavily-modded cities without issue.

Includes code adapted from Plop the Growables by algernon (Apache 2.0) and Custom Zones by dvovo (MIT). See [NOTICE.txt](RealZoningBuildingThemes/NOTICE.txt) and [LICENSES](RealZoningBuildingThemes/LICENSES/). Inspired by Building Themes by boformer.

This mod is released under the MIT License ([LICENSE](LICENSE)).
