namespace Game.Content
{
    /// <summary>
    /// Static template for a hero, loaded from content JSON. Runtime, per-player
    /// state (level, exp, equipped gear) lives in Game.Heroes.HeroInstance, which
    /// references a definition by Id.
    /// </summary>
    public class HeroDefinition
    {
        public string Id { get; set; }
        public string Name { get; set; }
        public Rarity Rarity { get; set; }

        public float BaseHp { get; set; }
        public float BaseAttack { get; set; }
        public float BaseDefense { get; set; }
        public float BaseSpeed { get; set; }

        public float GrowthHp { get; set; }
        public float GrowthAttack { get; set; }
        public float GrowthDefense { get; set; }
        public float GrowthSpeed { get; set; }

        public float BaseCritChance { get; set; }
        public float BaseCritDamageMultiplier { get; set; }

        public string SkillId { get; set; }
    }
}
