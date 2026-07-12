using System;
using System.Collections.Generic;
using System.Linq;
using Game.Content;

namespace Game.Combat
{
    /// <summary>
    /// Deterministic, turn-based battle resolver. Given two teams and an RNG seed it
    /// always produces the same BattleResult, so the exact same simulation can run
    /// server-side later as the source of truth while the client just replays the log.
    /// This class has zero UnityEngine dependencies so it can be unit tested with
    /// plain `dotnet test`.
    /// </summary>
    public static class BattleSimulator
    {
        public const int MaxRounds = 50;

        public static BattleResult Simulate(
            List<BattleCombatant> playerTeam, List<BattleCombatant> enemyTeam, int seed, int maxRounds = MaxRounds)
        {
            var rng = new Random(seed);
            var log = new List<BattleLogEntry>();
            int round = 0;

            while (round < maxRounds && AnyAlive(playerTeam) && AnyAlive(enemyTeam))
            {
                round++;
                var turnOrder = GetTurnOrder(playerTeam, enemyTeam);

                foreach (var actor in turnOrder)
                {
                    if (!actor.IsAlive) continue;
                    if (!AnyAlive(playerTeam) || !AnyAlive(enemyTeam)) break;

                    var enemies = actor.Side == BattleSide.Player ? enemyTeam : playerTeam;
                    var allies = actor.Side == BattleSide.Player ? playerTeam : enemyTeam;
                    if (!AnyAlive(enemies)) continue;

                    ResolveAction(actor, allies, enemies, rng, round, log);
                }
            }

            bool playerWon = AnyAlive(playerTeam) && !AnyAlive(enemyTeam);

            return new BattleResult
            {
                PlayerWon = playerWon,
                Rounds = round,
                Log = log,
                SurvivingPlayerHpPercent = AverageHpPercent(playerTeam)
            };
        }

        private static bool AnyAlive(List<BattleCombatant> team) => team.Any(c => c.IsAlive);

        private static float AverageHpPercent(List<BattleCombatant> team)
        {
            if (team.Count == 0) return 0f;
            return team.Average(c => c.HpPercent);
        }

        private static List<BattleCombatant> GetTurnOrder(List<BattleCombatant> playerTeam, List<BattleCombatant> enemyTeam)
        {
            return playerTeam.Concat(enemyTeam)
                .Where(c => c.IsAlive)
                .OrderByDescending(c => c.Stats.Speed)
                .ToList();
        }

        private static void ResolveAction(
            BattleCombatant actor, List<BattleCombatant> allies, List<BattleCombatant> enemies,
            Random rng, int round, List<BattleLogEntry> log)
        {
            if (actor.Skill == null)
            {
                var target = PickLowestCurrentHp(enemies);
                if (target == null) return;
                ExecuteDamage(actor, target, 1f, rng, round, log, BattleActionType.BasicAttack, null);
                return;
            }

            var skill = actor.Skill;
            var targets = ResolveTargets(skill.TargetType, actor, allies, enemies);
            if (targets.Count == 0) return;

            foreach (var target in targets)
            {
                switch (skill.EffectType)
                {
                    case SkillEffectType.Damage:
                        ExecuteDamage(actor, target, skill.Power, rng, round, log, BattleActionType.Skill, skill.Name);
                        break;
                    case SkillEffectType.Heal:
                        ExecuteHeal(actor, target, skill.Power, round, log, skill.Name);
                        break;
                    case SkillEffectType.BuffAttack:
                        target.BuffAttack(1f + skill.Power);
                        LogBuff(actor, target, skill, round, log);
                        break;
                    case SkillEffectType.BuffDefense:
                        target.BuffDefense(1f + skill.Power);
                        LogBuff(actor, target, skill, round, log);
                        break;
                }
            }
        }

        private static List<BattleCombatant> ResolveTargets(
            SkillTargetType targetType, BattleCombatant actor, List<BattleCombatant> allies, List<BattleCombatant> enemies)
        {
            switch (targetType)
            {
                case SkillTargetType.SingleEnemy:
                    var enemyTarget = PickLowestCurrentHp(enemies);
                    return enemyTarget != null ? new List<BattleCombatant> { enemyTarget } : new List<BattleCombatant>();
                case SkillTargetType.AllEnemies:
                    return enemies.Where(e => e.IsAlive).ToList();
                case SkillTargetType.SingleAlly:
                    var allyTarget = PickLowestHpPercent(allies);
                    return allyTarget != null ? new List<BattleCombatant> { allyTarget } : new List<BattleCombatant>();
                case SkillTargetType.Self:
                    return new List<BattleCombatant> { actor };
                default:
                    return new List<BattleCombatant>();
            }
        }

        private static BattleCombatant PickLowestCurrentHp(List<BattleCombatant> team) =>
            team.Where(c => c.IsAlive).OrderBy(c => c.CurrentHp).FirstOrDefault();

        private static BattleCombatant PickLowestHpPercent(List<BattleCombatant> team) =>
            team.Where(c => c.IsAlive).OrderBy(c => c.HpPercent).FirstOrDefault();

        private static void ExecuteDamage(
            BattleCombatant actor, BattleCombatant target, float powerMultiplier, Random rng,
            int round, List<BattleLogEntry> log, BattleActionType actionType, string skillName)
        {
            bool crit = rng.NextDouble() < actor.Stats.CritChance;
            float raw = actor.EffectiveAttack * powerMultiplier - target.EffectiveDefense * 0.5f;
            float amount = Math.Max(1f, raw);
            if (crit) amount *= actor.Stats.CritDamageMultiplier;

            target.ApplyDamage(amount);

            log.Add(new BattleLogEntry
            {
                Round = round,
                ActorName = actor.Name,
                ActionType = actionType,
                SkillName = skillName,
                TargetName = target.Name,
                Amount = amount,
                WasCrit = crit,
                WasHeal = false,
                TargetHpAfter = target.CurrentHp,
                TargetDefeated = !target.IsAlive
            });
        }

        private static void ExecuteHeal(
            BattleCombatant actor, BattleCombatant target, float powerMultiplier,
            int round, List<BattleLogEntry> log, string skillName)
        {
            float amount = actor.EffectiveAttack * powerMultiplier;
            target.ApplyHeal(amount);

            log.Add(new BattleLogEntry
            {
                Round = round,
                ActorName = actor.Name,
                ActionType = BattleActionType.Skill,
                SkillName = skillName,
                TargetName = target.Name,
                Amount = amount,
                WasCrit = false,
                WasHeal = true,
                TargetHpAfter = target.CurrentHp,
                TargetDefeated = false
            });
        }

        private static void LogBuff(
            BattleCombatant actor, BattleCombatant target, SkillDefinition skill, int round, List<BattleLogEntry> log)
        {
            log.Add(new BattleLogEntry
            {
                Round = round,
                ActorName = actor.Name,
                ActionType = BattleActionType.Skill,
                SkillName = skill.Name,
                TargetName = target.Name,
                Amount = skill.Power,
                WasCrit = false,
                WasHeal = false,
                TargetHpAfter = target.CurrentHp,
                TargetDefeated = false
            });
        }
    }
}
