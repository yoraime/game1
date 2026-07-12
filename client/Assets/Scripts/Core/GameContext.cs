using System.Collections.Generic;
using Game.Content;
using Game.Inventory;
using Game.Save;

namespace Game.Core
{
    /// <summary>
    /// Everything about the current play session in one place: loaded content,
    /// the player's save data, and the inventory service built from it. States and
    /// UI controllers read/write through this rather than passing many parameters.
    /// </summary>
    public class GameContext
    {
        public ContentDatabase Content { get; set; }
        public SaveData Save { get; set; }
        public InventoryService Inventory { get; set; }

        /// <summary>Hero instance ids chosen to fight, in turn-order-irrelevant list order.</summary>
        public List<string> ActiveTeamHeroInstanceIds { get; set; } = new List<string>();

        public const int MaxTeamSize = 3;
    }
}
