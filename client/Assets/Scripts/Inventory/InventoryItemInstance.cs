namespace Game.Inventory
{
    /// <summary>A specific owned copy of an item. Items are unique instances, not stacks.</summary>
    public class InventoryItemInstance
    {
        public string InstanceId { get; set; }
        public string DefinitionId { get; set; }

        /// <summary>HeroInstance.InstanceId currently wearing this item, or null if unequipped.</summary>
        public string EquippedByHeroInstanceId { get; set; }
    }
}
