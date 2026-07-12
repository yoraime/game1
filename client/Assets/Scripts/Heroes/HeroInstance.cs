using System;
using System.Collections.Generic;
using Game.Content;

namespace Game.Heroes
{
    /// <summary>
    /// Per-player runtime state for an owned hero. References its static template
    /// by DefinitionId rather than duplicating hero data.
    /// </summary>
    public class HeroInstance
    {
        public string InstanceId { get; set; }
        public string DefinitionId { get; set; }
        public int Level { get; set; } = 1;
        public int Exp { get; set; }

        /// <summary>Item instance id equipped per slot, or null if the slot is empty.</summary>
        public Dictionary<EquipmentSlot, string> EquippedItemInstanceIds { get; set; } =
            new Dictionary<EquipmentSlot, string>();

        public HeroInstance()
        {
        }

        public HeroInstance(string instanceId, string definitionId)
        {
            InstanceId = instanceId;
            DefinitionId = definitionId;
        }

        public static int ExpRequiredForLevel(int level) => 100 * level;

        /// <summary>
        /// Applies experience and resolves any resulting level-ups.
        /// Returns the number of levels gained.
        /// </summary>
        public int AddExp(int amount, int maxLevel = 60)
        {
            if (amount < 0) throw new ArgumentOutOfRangeException(nameof(amount));

            Exp += amount;
            int levelsGained = 0;
            while (Level < maxLevel && Exp >= ExpRequiredForLevel(Level))
            {
                Exp -= ExpRequiredForLevel(Level);
                Level++;
                levelsGained++;
            }
            return levelsGained;
        }
    }
}
