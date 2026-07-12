using System;
using System.Collections.Generic;
using System.Linq;
using Game.Gacha;

namespace Game.Core.Tests
{
    public class SummonServiceTests
    {
        private static List<SummonPoolEntry> MakePool() => new List<SummonPoolEntry>
        {
            new SummonPoolEntry { HeroDefinitionId = "common", Weight = 70 },
            new SummonPoolEntry { HeroDefinitionId = "rare", Weight = 25 },
            new SummonPoolEntry { HeroDefinitionId = "legendary", Weight = 5 }
        };

        [Fact]
        public void SameSeed_ProducesIdenticalSequence()
        {
            var results1 = SummonService.RollMulti(MakePool(), 50, new Random(123));
            var results2 = SummonService.RollMulti(MakePool(), 50, new Random(123));

            Assert.Equal(results1, results2);
        }

        [Fact]
        public void ManyRolls_RoughlyMatchWeightDistribution()
        {
            var pool = MakePool();
            var rng = new Random(999);
            var results = SummonService.RollMulti(pool, 20000, rng);

            double commonRate = results.Count(r => r == "common") / (double)results.Count;
            double legendaryRate = results.Count(r => r == "legendary") / (double)results.Count;

            Assert.InRange(commonRate, 0.65, 0.75);   // pool weight implies ~0.70
            Assert.InRange(legendaryRate, 0.03, 0.07); // pool weight implies ~0.05
        }

        [Fact]
        public void EmptyPool_Throws()
        {
            Assert.Throws<InvalidOperationException>(() =>
                SummonService.RollOnce(new List<SummonPoolEntry>(), new Random()));
        }
    }
}
