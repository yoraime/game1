namespace Game.Content
{
    /// <summary>
    /// Static template for an equippable item, loaded from content JSON.
    /// </summary>
    public class ItemDefinition
    {
        public string Id { get; set; }
        public string Name { get; set; }
        public Rarity Rarity { get; set; }
        public EquipmentSlot Slot { get; set; }

        public float HpBonus { get; set; }
        public float AttackBonus { get; set; }
        public float DefenseBonus { get; set; }
        public float SpeedBonus { get; set; }
    }
}
