# Slay the Spire 2 Entomancer Mod Full Handoff

## Current Goal

This mod started from `AshenHermitMod` and is being turned into a playable `Entomancer / 蜂群术士` character.

The current priority is:

1. Finish and validate visuals, scenes, and packaging in the standalone desktop project.
2. After standalone validation is stable, return to the main workspace and build the actual character mechanics on top of the character template.

The user has already said the latest standalone test passed and "this time there is no problem", so the workflow below is the stable one to preserve.

## Current Progress Update

The project has now moved beyond the original visuals-only stabilization phase.

Current state:

- the playable Entomancer uses a custom `EntomancerCardPool`
- the custom deck is no longer just Ironclad cards
- the first-pass pool was expanded to a safety floor of:
  - `8 Common`
  - `5 Uncommon`
  - `5 Rare`
- current intended starter deck:
  - `4x Strike`
  - `4x Defend`
  - `1x Honey`
  - `1x Spear Throw`
- card portraits have been switched away from the old shared placeholder logic
- card art now targets per-card filenames in `images/packed/card_portraits/entomancer/`
- standalone `images` was re-synced wholesale from the main mod so the folder tree now matches the main workspace more closely
- `images/atlases/power_atlas.sprites/` has been created for future custom Power icon `.tres` work

Current known art status:

- card PNG replacement is in progress
- Power small atlas icons (`.tres`) are still pending
- `images/powers/` was repaired from an accidental single remap file into a real directory
- placeholder fallback PNGs were added for:
  - `adaptation_power.png`
  - `hive_growth_power.png`
  - `human_beehive_power.png`
  - `swarm_focus_power.png`
- if card art appears missing in-game, first verify the game mod folder is using the newest DLL and newest PCK before assuming paths are wrong

Current power-icon conclusion:

- custom power icon `.tres` files are not strictly required for the mod to function
- vanilla prefers `res://images/atlases/power_atlas.sprites/<power_id>.tres`
- if that sprite does not exist, the atlas loader falls back to `res://images/powers/<power_id>.png`
- this fallback is now working again after the `images/powers` path repair

Important gameplay source files now in active use:

- `C:\Users\28998\Desktop\Slay the Spire 2\mod_starters\AshenHermitMod\src\Models\Characters\AshenHermit.cs`
- `C:\Users\28998\Desktop\Slay the Spire 2\mod_starters\AshenHermitMod\src\Models\CardPools\EntomancerCardPool.cs`
- `C:\Users\28998\Desktop\Slay the Spire 2\mod_starters\AshenHermitMod\src\Models\Cards\Entomancer`
- `C:\Users\28998\Desktop\Slay the Spire 2\mod_starters\AshenHermitMod\src\Models\Powers`
- `C:\Users\28998\Desktop\Slay the Spire 2\mod_starters\AshenHermitMod\src\Patches`

Important localization files now carrying real gameplay text:

- `C:\Users\28998\Desktop\Slay the Spire 2\mod_starters\AshenHermitMod\ashen_hermit_mod\localization\eng\cards.json`
- `C:\Users\28998\Desktop\Slay the Spire 2\mod_starters\AshenHermitMod\ashen_hermit_mod\localization\eng\powers.json`
- `C:\Users\28998\Desktop\Slay the Spire 2\mod_starters\AshenHermitMod\ashen_hermit_mod\localization\zhs\cards.json`
- `C:\Users\28998\Desktop\Slay the Spire 2\mod_starters\AshenHermitMod\ashen_hermit_mod\localization\zhs\powers.json`
- `C:\Users\28998\Desktop\Slay the Spire 2\mod_starters\AshenHermitMod\ashen_hermit_mod\localization\eng\characters.json`
- `C:\Users\28998\Desktop\Slay the Spire 2\mod_starters\AshenHermitMod\ashen_hermit_mod\localization\zhs\characters.json`

## Card-System Lessons Learned

### 1. Standalone card code must depend on `sts2.dll`, not on reverse-engineered source compiling cleanly

- custom card/power/pool/character code can live inside the mod
- gameplay inheritance should come from the game runtime DLLs
- do not copy large reverse-engineered gameplay source trees into the standalone build

### 2. Small custom pools cause real gameplay soft-locks

The following generators were confirmed to need more than a tiny demo pool:

- merchant inventory
- normal card rewards
- boss rewards
- event-generated card choices
- relic-generated card choices

Concrete constraints discovered:

- rewards filter out `Basic`
- merchants need at least `2` distinct non-Basic `Attack`, `2` distinct non-Basic `Skill`, and `1` non-Basic `Power`
- boss rewards need at least `3` distinct `Rare`
- `RoomFullOfCheese` wants `8` distinct `Common`
- `ColorfulPhilosophers` wants `3 Common + 3 Uncommon + 3 Rare`
- `InfestedAutomaton` needs at least `1` non-Basic `Power` and `1` non-Basic `0-cost` card
- `ScrollBoxes` needs at least `4 Common + 2 Uncommon`
- `SeaGlass` can request `5 Common + 5 Uncommon + 5 Rare`

This is why the first safe placeholder target became `8 Common + 5 Uncommon + 5 Rare`.

### 3. `Basic` starter cards should not be counted as reward stability

- starter `Strike` / `Defend` can remain `Basic`
- but reward/shop/event safety must be solved with separate non-Basic cards

### 4. SmartFormat mistakes can break whole UI flows

Observed failures:

- invalid placeholders cause raw text like `{Damage:diff()}` to appear in-game
- invalid placeholders can also contribute to submenu/card detail instability

Rules confirmed during this thread:

- use vanilla names like `VulnerablePower`
- do not use unsupported names like `Vulnerable`
- use `IfUpgraded:show:upgraded text|base text`
- do not use block forms like `{IfUpgraded}...{/IfUpgraded}`
- use supported pluralization helpers
- use `:diff()` in descriptions when preview text should reflect target-sensitive changes

### 5. Power descriptions need `smartDescription` for custom vars

Normal power `description` text reliably receives standard fields such as `Amount`, but custom vars like `{Block}` can leak raw unless a `smartDescription` entry is provided.

Additional refinement confirmed later:

- for custom powers using `{Amount}` in hover text, `smartDescription` is the safest path even when the power is a normal buff/debuff and not a skill-derived helper
- this is why `HiveGrowthPower` looked correct earlier while `AdaptationPower` did not
- `AdaptationPower`, `HumanBeehivePower`, and `SwarmFocusPower` were updated to use `smartDescription` too

### 6. Updating only the DLL is still not enough

For card/localization/resource fixes, always verify the actual game test uses:

- latest `ashen_hermit_mod.dll`
- latest `ashen_hermit_mod.pck`

Important nuance discovered later:

- Godot editor export in the standalone project is not a reliable source of the latest playable DLL by itself
- the real runtime DLL to trust is:
  - `C:\Users\28998\Desktop\AshenHermitMod_standalone\.godot\mono\temp\bin\Debug\ashen_hermit_mod.dll`
- do not accidentally grab reference-only outputs such as:
  - `.godot\mono\temp\obj\Debug\ref\ashen_hermit_mod.dll`
  - `.godot\mono\temp\obj\Debug\refint\ashen_hermit_mod.dll`
- the standalone PCK to trust is:
  - `C:\Users\28998\Desktop\AshenHermitMod_standalone\ashen_hermit_mod.pck`
- if a test seems to ignore recent changes, check timestamps in the actual game mod folder first

### 7. Card-library compatibility needed an extra custom-character patch

After the main card-text fixes, one remaining issue was that the in-run compendium / card-library path could darken the screen without fully opening when used as the custom character.

Most likely cause found in source:

- vanilla `NCardLibrary` assumes only built-in character pool filters
- `OnSubmenuOpened()` selects a filter by current character using a fixed internal map
- custom characters are not represented in that map by default

A Harmony patch was added to intercept Entomancer opens and route the card-library filter setup through a custom Entomancer pool predicate instead of the built-in fixed-character lookup.

Status at handoff time:

- patch added in source
- standalone build passed
- still needs in-game verification

## Additional Follow-Up Note

The in-run compendium/card-library path was later stabilized by redirecting the Entomancer pause-menu compendium button straight into `NCardLibrary` and applying a custom Entomancer filter patch there.

Current side effect:

- Entomancer cards temporarily reuse the vanilla `misc` / `other` library filter slot
- because of that, the Entomancer library view currently displaces the original curse/misc display in that slot instead of having a clean dedicated character filter

This is known and intentionally deferred for later cleanup. Do not mistake it for card pool corruption.

## Immediate Next-Thread Priorities

The user plans to start a fresh thread from here.

The most natural next mechanic/content targets are:

1. replace the starter relic with a real Entomancer relic
2. decide whether Entomancer should also get a custom relic pool instead of reusing `IroncladRelicPool`
3. decide whether Entomancer should get a custom potion pool instead of reusing `IroncladPotionPool`
4. finish Power small icon `.tres` resources
5. continue cleaning encyclopedia/card-library support only after the above core role identity pieces are in place

At handoff time, the current character file still reuses:

- `IroncladRelicPool`
- `IroncladPotionPool`
- `BurningBlood` as the starter relic

So the role identity is still incomplete even though the custom card pool is already in place.

## Latest Stable Status Before New Thread

At the end of this thread:

- card art is back to per-card portrait loading
- in-run compendium opens again
- custom power hover text is now behaving correctly
- character-select description was resynced so standalone no longer shows old Ironclad flavor text
- standalone was rebuilt successfully after the latest sync

The user plans to open a new thread focused on:

- starter relic replacement
- custom relic pool
- possibly custom potion pool

## Main Working Directories

Main project workspace:

- `C:\Users\28998\Desktop\Slay the Spire 2`

Main mod source inside the workspace:

- `C:\Users\28998\Desktop\Slay the Spire 2\mod_starters\AshenHermitMod`

Standalone desktop validation project:

- `C:\Users\28998\Desktop\AshenHermitMod_standalone`

Steam mod output location used by the actual game:

- `D:\SteamLibrary\steamapps\common\Slay the Spire 2\mods\Ashen Hermit`

## Core Workflow We Settled On

Do not try to do everything inside one Godot project.

Use this split workflow instead:

1. Edit and inspect scenes/resources in the main workspace.
2. Sync the needed mod files into the standalone desktop project.
3. In the standalone project, remove dependencies on root-game-only resource paths.
4. Copy required art/resources/import metadata into the standalone project so it can compile and package independently.
5. Build/test/export from the standalone project.
6. Only after visuals/package behavior are stable, go back to the main workspace and work on character mechanics.

## Why This Workflow Exists

We found a real tension between two environments:

- The main workspace is better for browsing original game scenes/resources and comparing against vanilla assets.
- The standalone project is better for building a self-contained mod DLL/PCK and validating whether the mod works without quietly depending on the main reverse-engineered workspace.

Trying to use only one project caused repeated failures:

- Missing scene dependencies in Godot.
- Wrong `res://` roots.
- DLL builds including duplicated game classes.
- PCK exports accidentally overriding original game assets.

## Character Direction and Naming

The role/theme changed from the `Ashen Hermit` template to a playable `Entomancer / 蜂群术士`.

Naming changes already made:

- English name: `Entomancer`
- Chinese name: `蜂群术士`

Text policy decided for now:

- Keep most gameplay text temporarily reusing Ironclad-style content.
- Replace actual custom mechanics and flavor text later.

## Art and Resource Reuse Strategy

The user chose to reuse Entomancer monster visuals as the temporary playable-character body.

Recommended reused assets:

- Entomancer Spine body and battle visuals
- Entomancer bug particle effect
- Hive-themed backgrounds and related visual theme assets

AI-generated assets:

- Character select illustrations
- Top-panel icons
- Miscellaneous portrait/UI art that should feel like a player character rather than a direct monster rip

## Important Files in the Main Workspace

### Character Battle Scene

- `C:\Users\28998\Desktop\Slay the Spire 2\mod_starters\AshenHermitMod\scenes\creature_visuals\ashen_hermit.tscn`

This scene was changed to use mod-private Entomancer assets and the core VFX script:

- `res://mod_starters/AshenHermitMod/animations/monsters/entomancer/entomancer_skel_data.tres`
- `res://mod_starters/AshenHermitMod/images/vfx/monsters/entomancer/entomancer_bug_particle.png`
- `res://src/Core/Nodes/Vfx/NEntomancerVfx.cs`

### Entomancer Spine Resource Definitions

- `C:\Users\28998\Desktop\Slay the Spire 2\mod_starters\AshenHermitMod\animations\monsters\entomancer\entomancer_skel_data.tres`
- `C:\Users\28998\Desktop\Slay the Spire 2\mod_starters\AshenHermitMod\animations\monsters\entomancer\entomancer.atlas.import`
- `C:\Users\28998\Desktop\Slay the Spire 2\mod_starters\AshenHermitMod\animations\monsters\entomancer\entomancer.skel.import`

These were patched so they no longer point to root game paths like:

- `res://animations/monsters/entomancer/...`

They now point to mod-private paths:

- `res://mod_starters/AshenHermitMod/animations/monsters/entomancer/entomancer.atlas`
- `res://mod_starters/AshenHermitMod/animations/monsters/entomancer/entomancer.skel`

### Existing Summary File

There is also an earlier short summary:

- `C:\Users\28998\Desktop\Slay the Spire 2\mod_starters\AshenHermitMod\THREAD_SUMMARY_2026-03-26.md`

## Important Files in the Standalone Project

### Standalone Project Root

- `C:\Users\28998\Desktop\AshenHermitMod_standalone`

### Standalone Project File

- `C:\Users\28998\Desktop\AshenHermitMod_standalone\project.godot`

This started as a minimal project file and was later expanded so the standalone environment behaved more like the main project.

### Standalone Mod C# Project

- `C:\Users\28998\Desktop\AshenHermitMod_standalone\ashen_hermit_mod.csproj`

This file had to be patched to exclude duplicate code that should come from `sts2.dll` rather than being compiled locally.

### Standalone Battle Scene

- `C:\Users\28998\Desktop\AshenHermitMod_standalone\scenes\creature_visuals\ashen_hermit.tscn`

This scene was also moved onto mod-private Entomancer resources rather than root-game Entomancer resources.

### Standalone Mod-Private Entomancer Asset Folder

- `C:\Users\28998\Desktop\AshenHermitMod_standalone\mod_starters\AshenHermitMod\animations\monsters\entomancer`
- `C:\Users\28998\Desktop\AshenHermitMod_standalone\mod_starters\AshenHermitMod\images\vfx\monsters\entomancer`

These folders must remain the private source of the playable character body in standalone.

## Most Important Technical Lessons

### 1. Do Not Let the Standalone Mod Depend on Root Entomancer Paths

If the standalone project keeps references like:

- `res://animations/monsters/entomancer/...`

then two bad outcomes can happen:

- The playable character body disappears because standalone is missing those resources or imports.
- The exported `.pck` overrides the vanilla enemy Entomancer resources in the actual game.

The stable solution is:

- keep the playable character using mod-private Entomancer paths under `res://mod_starters/AshenHermitMod/...`

### 2. Copying Only the DLL Is Not Enough

A repeated source of confusion was updating only:

- `ashen_hermit_mod.dll`

But not updating:

- `ashen_hermit_mod.pck`

Scene/resource fixes often live in the `.pck`, not the DLL.

If behavior does not change after a DLL rebuild, check whether the PCK is stale.

### 3. Do Not Compile Duplicated Game Code Into the Mod Assembly

The standalone C# project originally compiled duplicated code from:

- `src\Core\**\*.cs`
- `.godot\**\*.cs`
- `mod_starters\**\*.cs`
- `addons\mega_text\**\*.cs`
- `src\Nodes\Vfx\NEntomancerVfx.cs`

This caused:

- duplicate class definitions
- missing reverse-engineering helper types
- type mismatch between locally compiled classes and types from `sts2.dll`

The C# project was patched to exclude those paths.

### 4. The Correct Entomancer VFX Script Path Is the Core One

At one point the scene referenced:

- `res://src/Nodes/Vfx/NEntomancerVfx.cs`

This caused runtime problems.

The stable script reference is:

- `res://src/Core/Nodes/Vfx/NEntomancerVfx.cs`

### 5. Standalone Godot Cache and Import Data Matter

Some failures were not in source files but in imported cache/state:

- `.godot/imported`
- `.godot/editor`
- `uid_cache.bin`

There were cases where the scene parsed, the particle effect showed up, but the body did not render because standalone was missing Spine import products such as:

- `.spatlas`
- `.spskel`

There was also a critical case where the copied `.spatlas` still internally pointed to the wrong source path.

### 6. The `.spatlas` Internal `source_path` Can Be the Real Culprit

Even after the source files existed, this cached file could still contain the wrong source:

- `C:\Users\28998\Desktop\AshenHermitMod_standalone\.godot\imported\entomancer.atlas-453a5647a8fa6fd09cb8dda9f58e91cf.spatlas`

It originally pointed to:

- `res://animations/monsters/entomancer/entomancer.atlas`

It had to be changed to:

- `res://mod_starters/AshenHermitMod/animations/monsters/entomancer/entomancer.atlas`

Without this, the playable body could disappear while particles still showed.

### 7. Standalone Plugin/Bootstrap Differences Can Break Scene Loading

An editor error appeared in:

- `C:\Users\28998\Desktop\AshenHermitMod_standalone\addons\sentry\SentryInit.gd`

It expected a `/root/OneTimeInitialization` node that does not exist in standalone.

This was patched so the script safely returns if the node is absent.

## Troubleshooting History

### Problem: Standalone build had duplicate `NEntomancerVfx` definitions

Cause:

- same or equivalent source was compiled more than once

Fix:

- exclude duplicate source trees from `ashen_hermit_mod.csproj`

### Problem: Build errors in `src\Core`

Cause:

- reverse-engineered game source was being compiled locally instead of coming from `sts2.dll`

Fix:

- exclude `src\Core\**\*.cs` from the standalone build

### Problem: Original enemy Entomancer also broke in tests

Cause:

- exported mod resources were overriding root vanilla Entomancer paths

Fix:

- move playable character references onto mod-private paths
- disable root-level Entomancer duplicates in standalone before export

### Problem: Only particles were visible, no body

Possible causes encountered during the conversation:

- wrong `skel_data` path
- wrong `atlas` / `skel` internal references
- missing `.spatlas` / `.spskel`
- bad `.spatlas` `source_path`
- stale `.godot/imported` cache

### Problem: Scene parse errors such as `Expected '['`

Cause:

- broken file encoding or malformed text scene

Fix:

- rewrite the file as clean UTF-8 without BOM and verify the header starts with `[`

### Problem: Scene opened in main workspace but crashed or failed in standalone

Cause:

- standalone environment missing imported data or bootstrap support

Fixes used:

- clear standalone `.godot` caches
- sync required import metadata
- patch plugin/bootstrap scripts for standalone

## UI and Scene Work Already Touched

Across the conversation, these broad areas were already worked on:

- battle scene body switched to Entomancer visuals
- character naming changed to `Entomancer / 蜂群术士`
- character select UI/assets organized for AI replacement
- energy counter color pushed toward bright yellow
- card trail and UI color theme adjusted
- battle/merchant/rest-site facing and scene orientation discussed
- AI asset TODO list translated into Chinese and extended

Some of these may still need refinement, but the user's latest note says the current test round is good.

## Stable Workflow Checklist

When continuing this project in a new thread, use this order:

1. Edit the mod scene/resource in the main workspace.
2. Keep character-template logic separate from monster-template visuals.
3. Sync changed files into the standalone project.
4. Ensure all Entomancer references in standalone point to mod-private paths under `res://mod_starters/AshenHermitMod/...`.
5. Ensure the standalone build does not compile duplicated game code.
6. If the body disappears, inspect:
   - `entomancer_skel_data.tres`
   - `.atlas.import`
   - `.skel.import`
   - `.godot/imported/*.spatlas`
   - `.godot/imported/*.spskel`
7. Rebuild/export both DLL and PCK when testing in the game.
8. Only after the standalone presentation is stable, return to the main workspace and build the real character mechanics.

## Good Next Steps After This Handoff

Once the new thread starts, the recommended next phase is:

1. Treat standalone as the current validation environment.
2. Do a quick integrity check that the standalone Entomancer battle scene still renders correctly.
3. Then start building playable-character behavior using the character template rather than monster logic.
4. Move back to the main workspace for broader mechanic implementation after the standalone visual baseline is locked.

## Suggested New-Thread Prompt

Use this in a new conversation:

`先读这个交接文件，然后继续当前蜂群术士角色 mod 的独立版工作流：C:\Users\28998\Desktop\Slay the Spire 2\mod_starters\AshenHermitMod\FULL_THREAD_HANDOFF_2026-03-26.md`
