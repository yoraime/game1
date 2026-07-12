# Mobile RPG (working title)

A *League of Angels*-style mobile RPG: hero collection via gacha, gear/equipment,
turn-based auto-battle, and PvE campaign progression. This is **Milestone 1**: a
client-only, single-player vertical slice with local save data. See
[`docs/design/game-design-overview.md`](docs/design/game-design-overview.md) for the
full design doc (formulas, content inventory, roadmap for accounts/backend/PvP/guilds).

## Repo layout

```
client/     Unity project (open this folder in Unity Hub)
tests/      dotnet test project covering the core game logic — no Unity required
docs/       design docs
```

## Prerequisites

1. **Unity Hub** — already installed on this machine.
2. **Unity Editor 6000.5.3f1** — already installed (`C:\Program Files\Unity\Hub\Editor\6000.5.3f1`),
   pinned in `client/ProjectSettings/ProjectVersion.txt` so Hub opens the project with
   this exact version, no prompt.
3. **.NET SDK** — already installed on this machine (`dotnet --version` → 10.0.301),
   needed to run the test project.

## Opening the Unity project

Use **Open → Add project from disk** in Unity Hub and select the `client/` folder.
Everything is already set up and verified — see below — so it should just open and
run: `Packages/manifest.json` has both required packages
(`com.unity.nuget.newtonsoft-json`, `com.unity.textmeshpro`) pinned to versions
confirmed to resolve cleanly against this exact editor install, TextMeshPro's default
font/material assets are already imported (`Assets/TextMesh Pro/`), and
`Assets/Scenes/Boot.unity` already contains the full wired-up UI hierarchy.

## Boot scene: built and verified, not hand-wired

`Assets/Scenes/Boot.unity` was generated procedurally by
`Assets/Editor/SceneBuilder.cs` (menu: **Tools → Build Boot Scene**) rather than
built by hand in the Editor — it constructs the Canvas, all four screens
(MainMenu/CampaignMap/Battle/Summon), the nested roster panel, and `GameBootstrap`,
wiring every controller's serialized fields via `SerializedObject` instead of
dragging references in the Inspector. Rerun that menu command any time the hierarchy
needs to be regenerated (e.g. after adding a new controller field).

More importantly, the whole boot sequence has been exercised for real, not just
compiled: `Assets/Editor/PlaymodeSmokeTest.cs` (menu: **Tools → Run Playmode Smoke
Test**) opens the scene, enters Play mode, and after a few frames checks for
error/exception logs, confirms `MainMenuPanel` is active, and confirms a save file was
written — then exits Play mode and reports pass/fail via the process exit code, so it
runs headlessly (`Unity.exe -batchmode -nographics -projectPath client -executeMethod
Game.EditorTools.PlaymodeSmokeTest.RunSmokeTest`, **without** `-quit` — it exits
itself once done). Last run: **PASSED**, no errors, main menu reached, `save.json`
written with the expected starter hero/item/gold.

## Running the game logic tests (no Unity needed)

The gameplay logic that doesn't touch UnityEngine — content loading/validation, stat
math, the battle simulator, gacha, inventory rules, save/load — is linked into a plain
`dotnet test` project so it's verifiable without the Editor:

```
cd tests/Game.Core.Tests
dotnet test
```

Currently 29 tests, all passing, covering determinism of the battle simulator and
gacha rolls, content cross-reference validation, leveling math, and equip/unequip
rules.

## Trying it yourself

Open the project, open `Assets/Scenes/Boot.unity` if it isn't already open, press
Play. The smoke test already confirms the boot sequence works; this is about actually
playing it:

1. You should land on the main menu with 100 starting gold and one hero (Thorne) with
   a Rusty Sword in inventory but not yet equipped.
2. In the roster panel, cycle to Thorne, equip the Rusty Sword via the weapon cycle
   button — stats should update.
3. Go to Campaign, enter Stage 1, watch the battle log play out and resolve to
   Victory, press Continue.
4. Go to Summon, pull once (costs 50 gold) — confirm a new hero appears and gold
   decreases.
5. Stop and re-enter Play mode — confirm gold, heroes, equipment, and stage stars all
   persisted (save file lives at `%APPDATA%\..\LocalLow\DefaultCompany\client\save.json`
   in the Editor).

The UI is placeholder styling only (flat colored panels, no art pass) — that's in
scope for later, not Milestone 1.
