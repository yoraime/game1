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

1. **Unity Hub** — download from unity.com/download, install it.
2. In Unity Hub's **Installs** tab, install **Unity 6.3 LTS** (editor version
   `6000.3.0f1`, pinned in `client/ProjectSettings/ProjectVersion.txt`). When you open
   the project, Hub should offer to install a matching version automatically if you
   skip this step — either way works.
3. **.NET SDK** — already installed on this machine (`dotnet --version` → 10.0.301),
   needed to run the test project.

## Opening the Unity project

Use **Open → Add project from disk** in Unity Hub and select the `client/` folder —
**not** "New project". This repo ships `Assets/` (all game code and content) but
deliberately no `ProjectSettings/` beyond the version pin, no `Packages/manifest.json`,
and no `Library/`; Unity generates all of that with safe defaults the first time it
opens a folder that has an `Assets/` directory. This avoids shipping a hand-guessed
package manifest that might fail to resolve on your machine.

Once it's open, two packages need to be added manually via **Window → Package
Manager** (search each under the Unity Registry):

- **Newtonsoft Json** (`com.unity.nuget.newtonsoft-json`) — required; `ContentDatabase`
  and `SaveService` both use it to parse/serialize JSON.
- **TextMeshPro** (`com.unity.textmeshpro`) — required by the UI controllers. Unity
  will also prompt to "Import TMP Essential Resources" the first time you touch a TMP
  component in the editor; accept that prompt.

## Building the Boot scene (one-time manual setup)

There is no `Boot.unity` checked in — hand-authoring a Unity scene file outside the
Editor is unreliable (scenes are binary-adjacent YAML with GUID references Unity
manages), so this step has to happen in the Editor. Once you've installed Unity, this
is a good one to do together interactively rather than purely from a checklist — ask
and I can walk through it with you step by step. For reference, the hierarchy the
scripts expect:

```
Boot (scene)
└── Canvas (UI > Canvas, with an EventSystem)
    ├── MainMenuPanel          [MainMenuController]
    │   ├── GoldText           (TMP text)
    │   ├── CampaignButton     (Button)
    │   ├── SummonButton       (Button)
    │   └── RosterPanel        [RosterPanelController]
    │       ├── HeroNameText, HeroStatsText      (TMP text)
    │       └── NextHeroButton, PrevHeroButton, CycleWeaponButton,
    │           CycleArmorButton, CycleAccessoryButton   (Buttons)
    ├── CampaignMapPanel        [CampaignMapController]
    │   ├── StageNameText, StageInfoText         (TMP text)
    │   └── NextStageButton, PrevStageButton, EnterBattleButton, BackButton
    ├── BattleScreenPanel       [BattleScreenController]
    │   ├── StageNameText, LogText, ResultText   (TMP text)
    │   └── ContinueButton
    └── SummonScreenPanel       [SummonScreenController]
        ├── ResultText          (TMP text)
        └── SummonButton, BackButton
GameBootstrap (empty GameObject)  [GameBootstrap]
  -> drag MainMenuPanel / CampaignMapPanel / BattleScreenPanel / SummonScreenPanel
     into its four fields
```

Each `[Controller]` component's own serialized fields (root, text, buttons) get
wired to its own children the same way — drag the corresponding GameObject/component
into each Inspector slot.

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

## Manual playtest checklist (once the Boot scene is wired up)

1. Press Play. You should land on the main menu with 100 starting gold and one hero
   (Thorne) with a Rusty Sword in inventory but not yet equipped.
2. Open the roster panel, cycle to Thorne, equip the Rusty Sword via the weapon
   cycle button — stats should update.
3. Go to Campaign, enter Stage 1, watch the battle log play out and resolve to
   Victory, press Continue.
4. Go to Summon, pull once (costs 50 gold) — confirm a new hero appears and gold
   decreases.
5. Stop and re-enter Play mode (or close/reopen if testing a build) — confirm gold,
   heroes, equipment, and stage stars all persisted.
