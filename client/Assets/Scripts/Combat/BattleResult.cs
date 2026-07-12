using System.Collections.Generic;

namespace Game.Combat
{
    public class BattleResult
    {
        public bool PlayerWon { get; set; }
        public int Rounds { get; set; }
        public List<BattleLogEntry> Log { get; set; } = new List<BattleLogEntry>();

        /// <summary>Average remaining HP percent across the player's team; drives star rating.</summary>
        public float SurvivingPlayerHpPercent { get; set; }
    }
}
