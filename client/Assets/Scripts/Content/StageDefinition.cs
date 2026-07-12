using System.Collections.Generic;

namespace Game.Content
{
    /// <summary>
    /// Static definition of a campaign stage, loaded from content JSON.
    /// StageNumber determines default ordering; UnlockRequiresStageId (if set) must
    /// be cleared with at least one star before this stage can be entered.
    /// </summary>
    public class StageDefinition
    {
        public string Id { get; set; }
        public string Name { get; set; }
        public int StageNumber { get; set; }
        public string UnlockRequiresStageId { get; set; }

        public List<string> EnemyIds { get; set; } = new List<string>();

        public int RewardGold { get; set; }
        public int RewardExp { get; set; }

        /// <summary>
        /// Minimum surviving-player-HP percentage (0-100) required for 2 and 3 stars.
        /// A win always awards at least 1 star.
        /// </summary>
        public float TwoStarSurvivingHpPercent { get; set; } = 40f;
        public float ThreeStarSurvivingHpPercent { get; set; } = 80f;
    }
}
