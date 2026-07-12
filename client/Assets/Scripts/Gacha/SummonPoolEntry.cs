namespace Game.Gacha
{
    /// <summary>One weighted entry in a summon pool: a hero definition id and its pull weight.</summary>
    public class SummonPoolEntry
    {
        public string HeroDefinitionId { get; set; }
        public float Weight { get; set; }
    }
}
