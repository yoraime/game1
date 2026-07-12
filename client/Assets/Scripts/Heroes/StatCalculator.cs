using System.Collections.Generic;
using Game.Content;

namespace Game.Heroes
{
    /// <summary>
    /// Derives a hero's fully-resolved combat stats from its static definition,
    /// current level, and equipped items.
    /// </summary>
    public static class StatCalculator
    {
        public static HeroStats Calculate(HeroDefinition definition, int level, IEnumerable<ItemDefinition> equippedItems)
        {
            int levelsAboveOne = level - 1;

            var stats = new HeroStats
            {
                MaxHp = definition.BaseHp + definition.GrowthHp * levelsAboveOne,
                Attack = definition.BaseAttack + definition.GrowthAttack * levelsAboveOne,
                Defense = definition.BaseDefense + definition.GrowthDefense * levelsAboveOne,
                Speed = definition.BaseSpeed + definition.GrowthSpeed * levelsAboveOne,
                CritChance = definition.BaseCritChance,
                CritDamageMultiplier = definition.BaseCritDamageMultiplier
            };

            if (equippedItems != null)
            {
                foreach (var item in equippedItems)
                {
                    if (item == null) continue;
                    stats.MaxHp += item.HpBonus;
                    stats.Attack += item.AttackBonus;
                    stats.Defense += item.DefenseBonus;
                    stats.Speed += item.SpeedBonus;
                }
            }

            return stats;
        }

        public static HeroStats FromEnemy(EnemyDefinition enemy)
        {
            return new HeroStats
            {
                MaxHp = enemy.Hp,
                Attack = enemy.Attack,
                Defense = enemy.Defense,
                Speed = enemy.Speed,
                CritChance = enemy.CritChance,
                CritDamageMultiplier = enemy.CritDamageMultiplier
            };
        }
    }
}
