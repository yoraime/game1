using System;
using System.Collections.Generic;
using System.Linq;

namespace Game.Gacha
{
    /// <summary>
    /// Weighted-random hero summoning against a fixed pool. Takes an injected Random
    /// so pulls are reproducible in tests and so a server-side implementation can
    /// later reuse the exact same weighting logic with a server-seeded RNG.
    /// </summary>
    public static class SummonService
    {
        public static string RollOnce(IReadOnlyList<SummonPoolEntry> pool, Random rng)
        {
            if (pool == null || pool.Count == 0)
            {
                throw new InvalidOperationException("Summon pool is empty.");
            }

            float totalWeight = pool.Sum(e => e.Weight);
            if (totalWeight <= 0f)
            {
                throw new InvalidOperationException("Summon pool has no positive weight.");
            }

            double roll = rng.NextDouble() * totalWeight;
            double cumulative = 0;

            foreach (var entry in pool)
            {
                cumulative += entry.Weight;
                if (roll < cumulative)
                {
                    return entry.HeroDefinitionId;
                }
            }

            // Guards against floating point rounding landing exactly on the boundary.
            return pool[^1].HeroDefinitionId;
        }

        public static List<string> RollMulti(IReadOnlyList<SummonPoolEntry> pool, int count, Random rng)
        {
            if (count < 0) throw new ArgumentOutOfRangeException(nameof(count));

            var results = new List<string>(count);
            for (int i = 0; i < count; i++)
            {
                results.Add(RollOnce(pool, rng));
            }
            return results;
        }
    }
}
