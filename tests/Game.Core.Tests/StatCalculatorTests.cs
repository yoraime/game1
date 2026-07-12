using System.Collections.Generic;
using Game.Content;
using Game.Heroes;

namespace Game.Core.Tests
{
    public class StatCalculatorTests
    {
        private static HeroDefinition MakeDefinition() => new HeroDefinition
        {
            Id = "h1",
            Name = "Test Hero",
            BaseHp = 100,
            BaseAttack = 20,
            BaseDefense = 10,
            BaseSpeed = 5,
            GrowthHp = 10,
            GrowthAttack = 2,
            GrowthDefense = 1,
            GrowthSpeed = 0.5f,
            BaseCritChance = 0.1f,
            BaseCritDamageMultiplier = 1.5f
        };

        [Fact]
        public void Level1_NoItems_ReturnsBaseStats()
        {
            var stats = StatCalculator.Calculate(MakeDefinition(), 1, null);

            Assert.Equal(100, stats.MaxHp);
            Assert.Equal(20, stats.Attack);
            Assert.Equal(10, stats.Defense);
            Assert.Equal(5, stats.Speed);
        }

        [Fact]
        public void HigherLevel_AppliesGrowthPerLevelAboveOne()
        {
            var stats = StatCalculator.Calculate(MakeDefinition(), 6, null); // 5 levels above 1

            Assert.Equal(150, stats.MaxHp);   // 100 + 10*5
            Assert.Equal(30, stats.Attack);   // 20 + 2*5
        }

        [Fact]
        public void EquippedItems_AddFlatBonusesOnTopOfLeveledStats()
        {
            var items = new List<ItemDefinition>
            {
                new ItemDefinition { Id = "i1", AttackBonus = 5, HpBonus = 20 },
                new ItemDefinition { Id = "i2", DefenseBonus = 3, SpeedBonus = 2 }
            };

            var stats = StatCalculator.Calculate(MakeDefinition(), 1, items);

            Assert.Equal(120, stats.MaxHp);
            Assert.Equal(25, stats.Attack);
            Assert.Equal(13, stats.Defense);
            Assert.Equal(7, stats.Speed);
        }
    }
}
