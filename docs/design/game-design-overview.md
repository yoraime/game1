# Game Design Overview

Living design doc for the Milestone 1 vertical slice, plus the roadmap for what comes
after it. Update this alongside gameplay changes — it's the source of truth for
formulas and content, not the code comments.

## Core loop (Milestone 1)

Collect heroes (starter + gacha) → equip gear → send an active team of up to 3 heroes
into a campaign stage → auto-battle resolves deterministically → earn gold/exp/stars →
spend gold on more summons → repeat with a stronger roster.

## Stat system

Every hero and enemy resolves to a `HeroStats` block (`MaxHp`, `Attack`, `Defense`,
`Speed`, `CritChance`, `CritDamageMultiplier`) computed by
`Game.Heroes.StatCalculator`:

```
stat = BaseStat + GrowthStat * (Level - 1) + sum(equipped item bonuses for that stat)
```

Crit chance/damage come from the hero definition only (items don't roll crit in M1 —
a natural place to add affixes later). Enemies use `StatCalculator.FromEnemy`, which
reads their definition directly with no level scaling (enemy difficulty is authored
per-stage instead).

Leveling (`HeroInstance.AddExp`): exp required to clear level N is `100 * N`, linear.
No level cap tuning has been done yet — `maxLevel` defaults to 60.

## Combat

`Game.Combat.BattleSimulator.Simulate(playerTeam, enemyTeam, seed)` is a pure function:
same inputs and seed always produce the same `BattleResult`, including the full
`BattleLog`. This determinism is deliberate — it's what will let a Milestone 2 server
be the authority on battle outcomes while the client just replays the log for
presentation, with no risk of client/server drift.

Turn order: every living combatant on both sides, sorted by `Speed` descending each
round (stable order on ties), for up to `BattleSimulator.MaxRounds` (50) rounds. If
neither side is wiped by then it's scored as a loss for the player (avoids infinite
stalemates rather than trying to detect them).

Damage: `max(1, Attacker.Attack * powerMultiplier - Target.Defense * 0.5)`, then
`* CritDamageMultiplier` if a `Random.NextDouble() < Attacker.CritChance` roll hits.
`powerMultiplier` is `1.0` for a basic attack (used when a combatant has no skill) or
`SkillDefinition.Power` for a skill.

Skill targeting (`SkillTargetType`): `SingleEnemy`/`SingleAlly` pick the lowest
current-HP (enemy) or lowest HP% (ally) valid target; `AllEnemies` hits every living
enemy; `Self` targets the caster. Effect types: `Damage`, `Heal` (heals for
`Attack * Power`, capped at MaxHp), `BuffAttack`/`BuffDefense` (multiply the stat by
`1 + Power` for the rest of the battle).

## Gacha

`Game.Gacha.SummonService` does a weighted random pick against a pool
(`SummonPoolEntry.Weight`), given an injected `Random` so pulls are reproducible and
testable. Current pool weights, set in `SummonScreenController.WeightForRarity`:

| Rarity    | Weight | Approx. odds |
|-----------|-------:|-------------:|
| Common    | 60     | 60% |
| Rare      | 28     | 28% |
| Epic      | 10     | 10% |
| Legendary | 2      | 2%  |

A single summon costs 50 gold (`SummonScreenController.summonCost`). These numbers are
unbalanced placeholders for the vertical slice, not tuned economy — expect to revisit
once there's real playtesting. Worth moving pool weights into content JSON once rates
need to differ per hero rather than just per rarity.

## Campaign & stages

12 hand-authored stages (`Assets/Resources/Content/stages.json`), each unlocked by
clearing the previous one (`UnlockRequiresStageId`). A win always awards at least 1
star; 2 and 3 stars require the player's average surviving HP% to clear
`TwoStarSurvivingHpPercent` / `ThreeStarSurvivingHpPercent` (default 40% / 80%, tuned
tighter for the stage 12 boss at 30% / 65%). Best star count per stage persists in
`SaveData.StageStars`.

## Current content inventory

- **5 heroes**: Thorne (Common tank, self defense buff), Ember (Rare burst, single-target
  fireball), Mira (Rare support, single-target attack buff), Lyra (Epic healer,
  single-target heal), Aris (Legendary AoE, damage-all).
- **10 items**: 4 weapons / 3 armor / 3 accessories across Common→Legendary, each adding
  flat stat bonuses.
- **8 skills**: one per hero above, plus `skill_goblin_shot`, `skill_darkbolt`,
  `skill_dread_wave` for enemies.
- **6 enemies**: Slime, Goblin, Goblin Archer, Orc Brute, Dark Mage, and the stage-12
  boss Dreadlord.
- **12 stages**: `stage_01`..`stage_12`, ramping enemy composition, ending on the
  Dreadlord solo boss fight.

All content lives in `client/Assets/Resources/Content/*.json` and is validated at load
time by `ContentDatabase` (unknown skill/enemy references, duplicate ids, and stage
unlock cycles all throw `ContentValidationException` rather than failing silently —
covered by `tests/Game.Core.Tests/ContentDatabaseTests.cs`).

## Roadmap (not built yet)

### Milestone 2 — Accounts & backend
- ASP.NET Core API (`server/` project, using the already-installed .NET 10 SDK).
- Auth (start simple — device id or email/password), player profile.
- Server-authoritative currency, inventory, and gacha rolls — the client becomes a
  thin presentation layer over API calls instead of owning `SaveData` locally.
- `BattleSimulator` moves server-side unchanged (it already has zero UnityEngine
  dependencies) so the server can be the source of truth for stage clears and,
  eventually, PvP outcomes.
- Cloud save replaces `SaveService`'s local JSON file as the source of truth; the
  local file becomes an offline cache at most.

### Milestone 3 — Live-ops & social
- Asynchronous PvP arena (snapshot the opponent's team, run `BattleSimulator`
  server-side, no live matchmaking needed for a v1).
- Guilds, mail, login rewards, timed events, leaderboards.
- IAP shop (real-money gold/summon-currency purchases) — needs store integration
  (Google Play Billing / Apple StoreKit) and server-side receipt validation, which is
  itself a security-sensitive piece of Milestone 2's backend work.
