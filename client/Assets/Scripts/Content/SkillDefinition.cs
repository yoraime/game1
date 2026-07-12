namespace Game.Content
{
    public enum SkillEffectType
    {
        Damage,
        Heal,
        BuffAttack,
        BuffDefense
    }

    public enum SkillTargetType
    {
        SingleEnemy,
        AllEnemies,
        SingleAlly,
        Self
    }

    /// <summary>
    /// Static definition of a skill, loaded from content JSON. Power is a multiplier
    /// applied to the actor's Attack stat when the effect resolves (see BattleSimulator).
    /// </summary>
    public class SkillDefinition
    {
        public string Id { get; set; }
        public string Name { get; set; }
        public SkillEffectType EffectType { get; set; }
        public SkillTargetType TargetType { get; set; }
        public float Power { get; set; }
    }
}
