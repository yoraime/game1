using System;
using System.Collections.Generic;
using System.Linq;
using Game.Combat;
using Game.Content;

namespace Game.Core.Tests
{
    public class BattleSimulatorTests
    {
        private static Game.Heroes.HeroStats Stats(float hp, float atk, float def, float spd, float critChance = 0f, float critMult = 1.5f) =>
            new Game.Heroes.HeroStats { MaxHp = hp, Attack = atk, Defense = def, Speed = spd, CritChance = critChance, CritDamageMultiplier = critMult };

        [Fact]
        public void SameSeed_ProducesIdenticalBattleLog()
        {
            var (player1, enemy1) = BuildBasicMatchup();
            var (player2, enemy2) = BuildBasicMatchup();

            var result1 = BattleSimulator.Simulate(player1, enemy1, seed: 42);
            var result2 = BattleSimulator.Simulate(player2, enemy2, seed: 42);

            Assert.Equal(result1.PlayerWon, result2.PlayerWon);
            Assert.Equal(result1.Log.Count, result2.Log.Count);
            for (int i = 0; i < result1.Log.Count; i++)
            {
                Assert.Equal(result1.Log[i].ActorName, result2.Log[i].ActorName);
                Assert.Equal(result1.Log[i].TargetName, result2.Log[i].TargetName);
                Assert.Equal(result1.Log[i].Amount, result2.Log[i].Amount);
                Assert.Equal(result1.Log[i].WasCrit, result2.Log[i].WasCrit);
            }
        }

        [Fact]
        public void OverwhelminglyStrongerTeam_WinsAgainstWeakTeam()
        {
            var player = new List<BattleCombatant>
            {
                new BattleCombatant("Champion", BattleSide.Player, Stats(1000, 200, 50, 100), null)
            };
            var enemy = new List<BattleCombatant>
            {
                new BattleCombatant("Weakling", BattleSide.Enemy, Stats(50, 5, 0, 10), null)
            };

            var result = BattleSimulator.Simulate(player, enemy, seed: 1);

            Assert.True(result.PlayerWon);
        }

        [Fact]
        public void OverwhelminglyWeakerTeam_LosesAgainstStrongTeam()
        {
            var player = new List<BattleCombatant>
            {
                new BattleCombatant("Weakling", BattleSide.Player, Stats(50, 5, 0, 10), null)
            };
            var enemy = new List<BattleCombatant>
            {
                new BattleCombatant("Champion", BattleSide.Enemy, Stats(1000, 200, 50, 100), null)
            };

            var result = BattleSimulator.Simulate(player, enemy, seed: 1);

            Assert.False(result.PlayerWon);
        }

        [Fact]
        public void HealSkill_ProducesHealLogEntries()
        {
            var healSkill = new SkillDefinition
            {
                Id = "heal", Name = "Heal", EffectType = SkillEffectType.Heal, TargetType = SkillTargetType.SingleAlly, Power = 1.0f
            };

            var healer = new BattleCombatant("Healer", BattleSide.Player, Stats(500, 50, 10, 120), healSkill);
            var tank = new BattleCombatant("Tank", BattleSide.Player, Stats(300, 10, 5, 50), null);
            var enemy = new BattleCombatant("Enemy", BattleSide.Enemy, Stats(600, 30, 10, 40), null);

            var result = BattleSimulator.Simulate(
                new List<BattleCombatant> { healer, tank },
                new List<BattleCombatant> { enemy },
                seed: 7);

            Assert.Contains(result.Log, e => e.WasHeal);
        }

        [Fact]
        public void AllEnemiesTargetSkill_HitsEveryLivingEnemy()
        {
            var aoeSkill = new SkillDefinition
            {
                Id = "aoe", Name = "Nova", EffectType = SkillEffectType.Damage, TargetType = SkillTargetType.AllEnemies, Power = 1.0f
            };

            var caster = new BattleCombatant("Caster", BattleSide.Player, Stats(500, 100, 10, 200), aoeSkill);
            var e1 = new BattleCombatant("E1", BattleSide.Enemy, Stats(1000, 10, 0, 10), null);
            var e2 = new BattleCombatant("E2", BattleSide.Enemy, Stats(1000, 10, 0, 5), null);

            var result = BattleSimulator.Simulate(
                new List<BattleCombatant> { caster },
                new List<BattleCombatant> { e1, e2 },
                seed: 3,
                maxRounds: 1);

            var firstRoundHits = result.Log.Where(l => l.Round == 1 && l.ActorName == "Caster").Select(l => l.TargetName).ToList();
            Assert.Contains("E1", firstRoundHits);
            Assert.Contains("E2", firstRoundHits);
        }

        [Fact]
        public void Stalemate_DoesNotExceedMaxRoundsAndCountsAsPlayerLoss()
        {
            // Heavy defense reduces each hit to the 1-damage floor against 100 HP, so
            // neither side dies within 10 rounds and the simulation must hit the round cap.
            var player = new List<BattleCombatant>
            {
                new BattleCombatant("Rock", BattleSide.Player, Stats(100, 1, 1000, 10), null)
            };
            var enemy = new List<BattleCombatant>
            {
                new BattleCombatant("AlsoRock", BattleSide.Enemy, Stats(100, 1, 1000, 10), null)
            };

            var result = BattleSimulator.Simulate(player, enemy, seed: 5, maxRounds: 10);

            Assert.Equal(10, result.Rounds);
            Assert.False(result.PlayerWon);
        }

        private static (List<BattleCombatant> player, List<BattleCombatant> enemy) BuildBasicMatchup()
        {
            var fireball = new SkillDefinition
            {
                Id = "fireball", Name = "Fireball", EffectType = SkillEffectType.Damage, TargetType = SkillTargetType.SingleEnemy, Power = 1.5f
            };

            var player = new List<BattleCombatant>
            {
                new BattleCombatant("Ember", BattleSide.Player, Stats(750, 110, 30, 100, critChance: 0.3f), fireball),
                new BattleCombatant("Thorne", BattleSide.Player, Stats(1000, 70, 55, 75), null)
            };
            var enemy = new List<BattleCombatant>
            {
                new BattleCombatant("Goblin", BattleSide.Enemy, Stats(260, 45, 15, 90), null),
                new BattleCombatant("Orc", BattleSide.Enemy, Stats(500, 70, 30, 70), null)
            };

            return (player, enemy);
        }
    }
}
