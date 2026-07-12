using Game.Content;
using Game.Heroes;

namespace Game.Combat
{
    public enum BattleSide
    {
        Player,
        Enemy
    }

    /// <summary>
    /// A single participant in a battle: resolved stats plus mutable battle-only state
    /// (current HP, buffs). Built fresh for each battle from a HeroInstance/EnemyDefinition
    /// and discarded afterwards — battles never mutate persistent hero data directly.
    /// </summary>
    public class BattleCombatant
    {
        public string Name { get; }
        public BattleSide Side { get; }
        public HeroStats Stats { get; }
        public SkillDefinition Skill { get; }

        public float CurrentHp { get; private set; }
        public float AttackBuffMultiplier { get; private set; } = 1f;
        public float DefenseBuffMultiplier { get; private set; } = 1f;

        public bool IsAlive => CurrentHp > 0f;

        public BattleCombatant(string name, BattleSide side, HeroStats stats, SkillDefinition skill)
        {
            Name = name;
            Side = side;
            Stats = stats;
            Skill = skill;
            CurrentHp = stats.MaxHp;
        }

        public float EffectiveAttack => Stats.Attack * AttackBuffMultiplier;
        public float EffectiveDefense => Stats.Defense * DefenseBuffMultiplier;

        public void ApplyDamage(float amount)
        {
            CurrentHp -= amount;
            if (CurrentHp < 0f) CurrentHp = 0f;
        }

        public void ApplyHeal(float amount)
        {
            CurrentHp += amount;
            if (CurrentHp > Stats.MaxHp) CurrentHp = Stats.MaxHp;
        }

        public void BuffAttack(float multiplier) => AttackBuffMultiplier *= multiplier;
        public void BuffDefense(float multiplier) => DefenseBuffMultiplier *= multiplier;

        public float HpPercent => Stats.MaxHp <= 0f ? 0f : CurrentHp / Stats.MaxHp * 100f;
    }
}
