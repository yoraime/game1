using System;
using System.Collections.Generic;
using Game.Heroes;
using Game.Inventory;

namespace Game.Save
{
    /// <summary>The full persisted state of a player's game.</summary>
    public class SaveData
    {
        public string PlayerId { get; set; } = Guid.NewGuid().ToString();
        public int Gold { get; set; }
        public List<HeroInstance> Heroes { get; set; } = new List<HeroInstance>();
        public List<InventoryItemInstance> Items { get; set; } = new List<InventoryItemInstance>();

        /// <summary>Stars earned (1-3) keyed by StageDefinition.Id, for stages cleared at least once.</summary>
        public Dictionary<string, int> StageStars { get; set; } = new Dictionary<string, int>();
    }
}
