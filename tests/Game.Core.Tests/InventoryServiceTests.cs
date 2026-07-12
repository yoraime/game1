using System;
using Game.Content;
using Game.Heroes;
using Game.Inventory;

namespace Game.Core.Tests
{
    public class InventoryServiceTests
    {
        [Fact]
        public void EquipItem_AssignsToHeroSlotAndMarksItemEquipped()
        {
            var inventory = new InventoryService();
            var item = inventory.AddItem("item_iron_sword", "inst1");
            var hero = new HeroInstance("hero1", "hero_ember");
            var def = new ItemDefinition { Id = "item_iron_sword", Slot = EquipmentSlot.Weapon, AttackBonus = 22 };

            inventory.Equip(hero, item.InstanceId, def);

            Assert.Equal(hero.InstanceId, item.EquippedByHeroInstanceId);
            Assert.Equal(item.InstanceId, hero.EquippedItemInstanceIds[EquipmentSlot.Weapon]);
        }

        [Fact]
        public void EquipSecondItemInSameSlot_UnequipsThePrevious()
        {
            var inventory = new InventoryService();
            var sword1 = inventory.AddItem("item_rusty_sword", "s1");
            var sword2 = inventory.AddItem("item_iron_sword", "s2");
            var hero = new HeroInstance("hero1", "hero_ember");
            var def1 = new ItemDefinition { Id = "item_rusty_sword", Slot = EquipmentSlot.Weapon };
            var def2 = new ItemDefinition { Id = "item_iron_sword", Slot = EquipmentSlot.Weapon };

            inventory.Equip(hero, sword1.InstanceId, def1);
            inventory.Equip(hero, sword2.InstanceId, def2);

            Assert.Null(sword1.EquippedByHeroInstanceId);
            Assert.Equal(hero.InstanceId, sword2.EquippedByHeroInstanceId);
            Assert.Equal(sword2.InstanceId, hero.EquippedItemInstanceIds[EquipmentSlot.Weapon]);
        }

        [Fact]
        public void EquipItemAlreadyWornByAnotherHero_Throws()
        {
            var inventory = new InventoryService();
            var sword = inventory.AddItem("item_iron_sword", "s1");
            var heroA = new HeroInstance("heroA", "hero_ember");
            var heroB = new HeroInstance("heroB", "hero_thorne");
            var def = new ItemDefinition { Id = "item_iron_sword", Slot = EquipmentSlot.Weapon };

            inventory.Equip(heroA, sword.InstanceId, def);

            Assert.Throws<InvalidOperationException>(() => inventory.Equip(heroB, sword.InstanceId, def));
        }

        [Fact]
        public void Unequip_ClearsBothSides()
        {
            var inventory = new InventoryService();
            var sword = inventory.AddItem("item_iron_sword", "s1");
            var hero = new HeroInstance("hero1", "hero_ember");
            var def = new ItemDefinition { Id = "item_iron_sword", Slot = EquipmentSlot.Weapon };
            inventory.Equip(hero, sword.InstanceId, def);

            inventory.Unequip(hero, EquipmentSlot.Weapon);

            Assert.Null(sword.EquippedByHeroInstanceId);
            Assert.False(hero.EquippedItemInstanceIds.ContainsKey(EquipmentSlot.Weapon));
        }
    }
}
