# B9 Aerospace for KSP 1.12 (unofficial update)

B9 Aerospace 6.6.0, by bac9, Taverius, K3|Chris and contributors, was last released for KSP 1.8. This is an
**unofficial update for KSP 1.12.x**. It fixes the B9 files that error or misbehave on 1.12, and adds Waterfall
plumes, inventory and EVA construction support, and a few fixes for B9's landing gear and drag. It is not made or
endorsed by the B9 team.

The `.version` files say **6.6.1**, for KSP 1.12.0 to 1.12.99.

Tested on KSP 1.12.5. The game loads with 0 errors and 0 exceptions, and all 241 B9 parts spawn in flight without
exceptions. Engines, RCS, IVAs, landing gear, inventories and the animated parts were checked in game.

![Waterfall plumes on B9 engines](docs/waterfall_plumes.png)

## What's in GameData

| Folder | What it is |
|---|---|
| `B9_Aerospace`, `B9_Aerospace_HX`, `B9_Aerospace_Legacy` | All of B9 Aerospace 6.6.0, with the 17 fixed files listed below |
| `B9_Aerospace_Upgrades` | New: Waterfall plumes, inventory sizes, the tiny air brake, entry-cost and landing-gear fixes |
| `B9AnimationModules` | blowfish's B9 Animation Modules 1.7.0, rebuilt for KSP 1.12.5 (code unchanged) |
| `B9PSDragCubeFix` | New: removes a stale duplicate drag cube that B9PartSwitch leaves on 32 B9 parts |
| `KSPWheelGroundFix` | New: fixes KSPWheel gear that stay "touching the ground" after retracting, and gives B9's HDG gear stock-style autostrut |

## Install

1. Install these first, from CKAN or their own downloads: **ModuleManager, B9PartSwitch, Firespitter Core,
   SmokeScreen, RasterPropMonitor, Waterfall, KSPWheel**.
2. Download this repo (Code > Download ZIP) and copy everything inside its `GameData` folder into your KSP's
   `GameData` folder.

Things to avoid:
- Don't also install B9 Aerospace or B9 Animation Modules from CKAN. This replaces both, and CKAN would clash with
  these files.
- Never unzip the original B9 6.6.0 downloads over a 1.12 game. They carry KSP 1.8 copies of B9PartSwitch,
  RasterPropMonitor, Firespitter, SmokeScreen and ModuleManager that would replace your current ones.

## What changed from B9 Aerospace 6.6.0

### Fixes to B9's own files (17 files)

1. `*.version` (3 files): KSP 1.12, version 6.6.1, and the upstream update URL removed so version checkers don't
   point at the old release.
2. `B9_Aerospace_Legacy/Parts/Cockpit_MK2_Adapter_M125/Cockpit_MK2_Adapter_M125.cfg`: added the missing closing
   brace of the part.
3. RCS sound (9 parts: 5 in `Control_RCS_Blocks`, 2 in `Control_RCS_Shielded`, and the S2 and HL cockpits' own
   RCS): the `AUDIO_MULTI_POOL` had no `transformName`, so the thrusters were silent.
4. `Props/B9_MFD/B9_MFD.cfg`: `iconShadowShift = 1` is now `1,1` (and `2` is now `2,2`). RasterPropMonitor 1.x needs
   a 2D value, so the orbit display errored on every MFD.
5. `Props/B9_RockerSwitch/rockerswitch.cfg`: removed a placeholder switch module that animated a nonexistent
   `testanim` and errored in every cockpit.
6. `B9_Aerospace_HX/Parts/Structure_HX/model_hx_size2_hangar.cfg` and `model_hx_size3_hangar.cfg`: the cargo bay
   named attach nodes `top`/`bottom` that don't exist (they are `top0`/`bottom0`), which broke its end-node check.

### Added in `B9_Aerospace_Upgrades`

- **Inventory and EVA construction (KSP 1.11+).** Sizes were fitted against all of stock's parts: small parts can be
  stored (packed volume = their size in litres), medium parts can only be moved in EVA construction, and big parts
  get neither, like stock. All 11 crewed B9 parts get inventories sized after their nearest stock counterpart.
- **Waterfall plumes** for 10 engines (every mode of the multi-mode engines, 15 plumes) and 11 RCS parts. Only the
  old flame particles are removed; B9's smoke trails and sounds stay. The plume templates are copied from Nertea's
  Stock Waterfall Effects 0.8.0 and renamed `b9-...`, so they never clash with Stock Waterfall Effects. Solid motors
  (T2, T2A, MSR) keep their original effects. The turbofans are faint on purpose, like stock's Wheesley.
- **Surface Mounted Air Brake (Tiny):** B9's surface air brake at half size, reusing B9's model. A quarter of the
  area, so a quarter of the braking, mass (2.5 kg) and drag: four tiny brakes equal one standard brake. It always
  sits in the same tech node as the standard brake, at half its costs.
- **Decimal entry cost fix:** KSP needs a part's `entryCost` to be a whole number. Mods that multiply costs (for
  example Probes Before Crew's x2.5) can make B9 parts vanish. A final patch rounds them.
- **HDG landing gear suspension:** B9's HDG gear configs were written for an older KSPWheel. On KSPWheel 0.16 the
  main gear sank to the bottom of their travel and scraped the runway. Each HDG wheel now carries a load share of 2,
  so the mains sit at half travel. The Spring Rating slider still works on top.
- **HDG landing gear autostrut:** stock KSP locks every stock wheel's autostrut to the heaviest part, and KSPWheel
  gear don't get that. On light wing parts the plane can jitter on the runway. The four HDG gears now get the same
  locked autostrut as stock wheels (needs `KSPWheelGroundFix`).

### Plugins

- **B9 Animation Modules 1.7.0**, rebuilt against KSP 1.12.5 with no code change. Intake, throttle-heat and
  multi-mode animations were tested in flight.
- **B9PSDragCubeFix:** B9PartSwitch 2.21 logs `Cannot reassign cube weights` on 32 B9 parts. When such a part starts
  in flight, the part ends up averaging its correct drag cube with a stale one (front faces up to 3% and sides up to
  about 20% too draggy). This removes the stale copy a moment later. It does nothing once B9PartSwitch is fixed, and
  B9PartSwitch still logs its own message.
- **KSPWheelGroundFix:** if a KSPWheel gear is retracted while its wheel still touches the ground (pressing G right
  at lift-off), KSPWheel 0.16.14 leaves the part marked as touching the ground for the rest of the flight. KSP then
  treats the craft as landed, refuses time warp ("cannot warp while moving over terrain") and shakes the camera.
  This clears the stale flag once the craft is more than 20 m above the terrain. It also holds the HDG autostrut
  module above.

### Kept on purpose

- **Firespitter:** B9 uses it for the VA1/VS1 VTOL swivel and the turbofan fan spin, which have no stock equivalent.
  Both were tested on 1.12.

![B9 S2 and HL cockpits with RasterPropMonitor](docs/rpm_ivas_S2_and_HL.png)

## Known issues

- B9's MFDs include pages for SCANsat, MechJeb, VesselView, EngineIgnitor and KSF navigation. RasterPropMonitor logs
  "Cannot find an InternalModule" for each one that isn't installed and skips it. Removing the pages would shift the
  MFD buttons.
- The S2 cockpit's interior model has no cockpit light, so its light switch does nothing.
- A NullReferenceException in KSP's pooled audio when the scene changes while RCS is firing. Stock's RV-105 does the
  same, so it's a stock bug.
- The D-30F7's hot core shows through its open front face. On a real craft that face is covered by the fuselage.

## Removing it

- Upgrades only: delete `B9_Aerospace_Upgrades`, `B9PSDragCubeFix` and `KSPWheelGroundFix`.
- Everything: also delete `B9_Aerospace`, `B9_Aerospace_HX`, `B9_Aerospace_Legacy` and `B9AnimationModules`. Craft
  and saves that use B9 parts will then fail to load them.

## Source

The three plugins' source is in `Source/`. Each is one small C# library built against KSP 1.12.5's
`KSP_x64_Data/Managed` assemblies (`Assembly-CSharp.dll` and the `UnityEngine*.dll` files).

## Credits

- **B9 Aerospace:** bac9, Taverius, K3|Chris, and the contributors listed in `GameData/B9_Aerospace/README.md`.
- **B9 Animation Modules** and **B9PartSwitch:** blowfish.
- **Waterfall plume templates:** Nertea, from Stock Waterfall Effects 0.8.0. **Waterfall:** Nertea and its
  maintainers.
- **KSPWheel:** shadowmage.
- **This 1.12 update:** Phil Nutt.

## Licence

This update is free. Don't sell it or put it behind a paywall. Details per folder are in [LICENSE.md](LICENSE.md):

- `B9_Aerospace`, `B9_Aerospace_HX`, `B9_Aerospace_Legacy`: B9 Aerospace's own licence,
  [CC BY-NC-SA 3.0](https://creativecommons.org/licenses/by-nc-sa/3.0/). This update's changes to them are shared
  under the same licence.
- `B9_Aerospace_Upgrades`: [CC BY-NC-SA 4.0](https://creativecommons.org/licenses/by-nc-sa/4.0/).
- `B9AnimationModules`: LGPL-3.0 (blowfish), as upstream.
- `B9PSDragCubeFix`, `KSPWheelGroundFix` and their source: MIT.
