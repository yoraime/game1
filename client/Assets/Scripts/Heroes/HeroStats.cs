namespace Game.Heroes
{
    /// <summary>
    /// Fully-resolved combat stats for a hero or enemy at a point in time
    /// (base + level growth + equipment bonuses already applied).
    /// </summary>
    public class HeroStats
    {
        public float MaxHp { get; set; }
        public float Attack { get; set; }
        public float Defense { get; set; }
        public float Speed { get; set; }
        public float CritChance { get; set; }
        public float CritDamageMultiplier { get; set; }
    }
}
