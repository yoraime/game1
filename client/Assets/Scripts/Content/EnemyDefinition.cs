namespace Game.Content
{
    /// <summary>
    /// Static definition of an enemy combatant, loaded from content JSON and
    /// referenced by StageDefinition.EnemyIds.
    /// </summary>
    public class EnemyDefinition
    {
        public string Id { get; set; }
        public string Name { get; set; }

        public float Hp { get; set; }
        public float Attack { get; set; }
        public float Defense { get; set; }
        public float Speed { get; set; }

        public float CritChance { get; set; }
        public float CritDamageMultiplier { get; set; }

        public string SkillId { get; set; }
    }
}
