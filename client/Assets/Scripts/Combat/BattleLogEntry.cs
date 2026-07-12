namespace Game.Combat
{
    public enum BattleActionType
    {
        BasicAttack,
        Skill
    }

    /// <summary>One resolved action in a battle, in the order it occurred.</summary>
    public class BattleLogEntry
    {
        public int Round { get; set; }
        public string ActorName { get; set; }
        public BattleActionType ActionType { get; set; }
        public string SkillName { get; set; }
        public string TargetName { get; set; }
        public float Amount { get; set; }
        public bool WasCrit { get; set; }
        public bool WasHeal { get; set; }
        public float TargetHpAfter { get; set; }
        public bool TargetDefeated { get; set; }
    }
}
