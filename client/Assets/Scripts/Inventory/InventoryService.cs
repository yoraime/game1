using System;
using System.Collections.Generic;
using System.Linq;
using Game.Content;
using Game.Heroes;

namespace Game.Inventory
{
    /// <summary>
    /// Owns the player's item instances and the equip/unequip rules: one item per
    /// slot per hero, and an item can only be equipped by one hero at a time.
    /// </summary>
    public class InventoryService
    {
        public List<InventoryItemInstance> Items { get; } = new List<InventoryItemInstance>();

        public InventoryItemInstance AddItem(string definitionId, string instanceId = null)
        {
            var item = new InventoryItemInstance
            {
                InstanceId = instanceId ?? Guid.NewGuid().ToString(),
                DefinitionId = definitionId
            };
            Items.Add(item);
            return item;
        }

        public void Equip(HeroInstance hero, string itemInstanceId, ItemDefinition itemDefinition)
        {
            var item = Items.FirstOrDefault(i => i.InstanceId == itemInstanceId);
            if (item == null)
            {
                throw new InvalidOperationException($"No item instance '{itemInstanceId}' in inventory.");
            }
            if (!string.IsNullOrEmpty(item.EquippedByHeroInstanceId) &&
                item.EquippedByHeroInstanceId != hero.InstanceId)
            {
                throw new InvalidOperationException($"Item '{itemInstanceId}' is already equipped by another hero.");
            }

            // Swap out whatever currently occupies this slot on this hero.
            if (hero.EquippedItemInstanceIds.TryGetValue(itemDefinition.Slot, out var currentItemId) &&
                currentItemId != itemInstanceId)
            {
                Unequip(hero, itemDefinition.Slot);
            }

            item.EquippedByHeroInstanceId = hero.InstanceId;
            hero.EquippedItemInstanceIds[itemDefinition.Slot] = item.InstanceId;
        }

        public void Unequip(HeroInstance hero, EquipmentSlot slot)
        {
            if (!hero.EquippedItemInstanceIds.TryGetValue(slot, out var itemInstanceId)) return;

            var item = Items.FirstOrDefault(i => i.InstanceId == itemInstanceId);
            if (item != null) item.EquippedByHeroInstanceId = null;

            hero.EquippedItemInstanceIds.Remove(slot);
        }

        public List<ItemDefinition> GetEquippedItemDefinitions(
            HeroInstance hero, IReadOnlyDictionary<string, ItemDefinition> itemDefinitionsById)
        {
            var result = new List<ItemDefinition>();
            foreach (var itemInstanceId in hero.EquippedItemInstanceIds.Values)
            {
                var instance = Items.FirstOrDefault(i => i.InstanceId == itemInstanceId);
                if (instance != null && itemDefinitionsById.TryGetValue(instance.DefinitionId, out var def))
                {
                    result.Add(def);
                }
            }
            return result;
        }
    }
}
