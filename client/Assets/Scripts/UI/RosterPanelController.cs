using System.Linq;
using Game.Content;
using Game.Core;
using Game.Heroes;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Game.UI
{
    /// <summary>
    /// Shows one owned hero at a time (cycled with Next/Prev) with its resolved
    /// stats and equipped gear, and lets each equipment slot be cycled through the
    /// unequipped items that fit it (including an "empty" option).
    /// </summary>
    public class RosterPanelController : MonoBehaviour
    {
        [SerializeField] private TMP_Text heroNameText;
        [SerializeField] private TMP_Text heroStatsText;
        [SerializeField] private Button nextHeroButton;
        [SerializeField] private Button prevHeroButton;
        [SerializeField] private Button cycleWeaponButton;
        [SerializeField] private Button cycleArmorButton;
        [SerializeField] private Button cycleAccessoryButton;

        private GameContext _context;
        private int _index;

        public void Initialize(GameContext context)
        {
            _context = context;

            nextHeroButton.onClick.AddListener(() => StepHero(1));
            prevHeroButton.onClick.AddListener(() => StepHero(-1));
            cycleWeaponButton.onClick.AddListener(() => CycleEquip(EquipmentSlot.Weapon));
            cycleArmorButton.onClick.AddListener(() => CycleEquip(EquipmentSlot.Armor));
            cycleAccessoryButton.onClick.AddListener(() => CycleEquip(EquipmentSlot.Accessory));
        }

        private void StepHero(int direction)
        {
            int count = _context.Save.Heroes.Count;
            if (count == 0) return;
            _index = (_index + direction + count) % count;
            Refresh();
        }

        public void Refresh()
        {
            var heroes = _context.Save.Heroes;
            if (heroes.Count == 0)
            {
                heroNameText.text = "No heroes owned";
                heroStatsText.text = string.Empty;
                return;
            }

            _index = Mathf.Clamp(_index, 0, heroes.Count - 1);
            var hero = heroes[_index];
            var def = _context.Content.Heroes[hero.DefinitionId];
            var equippedDefs = _context.Inventory.GetEquippedItemDefinitions(hero, _context.Content.Items);
            var stats = StatCalculator.Calculate(def, hero.Level, equippedDefs);

            heroNameText.text = $"{def.Name}  (Lv {hero.Level}, {def.Rarity})";
            heroStatsText.text =
                $"HP {stats.MaxHp:0}   ATK {stats.Attack:0}   DEF {stats.Defense:0}   SPD {stats.Speed:0}\n" +
                $"Weapon: {SlotDisplayName(hero, EquipmentSlot.Weapon)}\n" +
                $"Armor: {SlotDisplayName(hero, EquipmentSlot.Armor)}\n" +
                $"Accessory: {SlotDisplayName(hero, EquipmentSlot.Accessory)}";
        }

        private string SlotDisplayName(HeroInstance hero, EquipmentSlot slot)
        {
            if (!hero.EquippedItemInstanceIds.TryGetValue(slot, out var itemInstanceId))
            {
                return "(empty)";
            }
            var instance = _context.Inventory.Items.FirstOrDefault(i => i.InstanceId == itemInstanceId);
            if (instance == null) return "(empty)";
            return _context.Content.Items.TryGetValue(instance.DefinitionId, out var def) ? def.Name : instance.DefinitionId;
        }

        /// <summary>Cycles the given slot through: empty -> item A -> item B -> ... -> empty.</summary>
        private void CycleEquip(EquipmentSlot slot)
        {
            if (_context.Save.Heroes.Count == 0) return;
            var hero = _context.Save.Heroes[_index];

            var candidates = _context.Inventory.Items
                .Where(i => _context.Content.Items.TryGetValue(i.DefinitionId, out var def) && def.Slot == slot)
                .Where(i => string.IsNullOrEmpty(i.EquippedByHeroInstanceId) || i.EquippedByHeroInstanceId == hero.InstanceId)
                .ToList();

            int currentIndex = 0; // 0 == empty
            if (hero.EquippedItemInstanceIds.TryGetValue(slot, out var currentItemId))
            {
                var foundIndex = candidates.FindIndex(i => i.InstanceId == currentItemId);
                if (foundIndex >= 0) currentIndex = foundIndex + 1;
            }

            int totalOptions = candidates.Count + 1;
            int nextIndex = (currentIndex + 1) % totalOptions;

            if (nextIndex == 0)
            {
                _context.Inventory.Unequip(hero, slot);
            }
            else
            {
                var nextItem = candidates[nextIndex - 1];
                var itemDef = _context.Content.Items[nextItem.DefinitionId];
                _context.Inventory.Equip(hero, nextItem.InstanceId, itemDef);
            }

            Refresh();
        }
    }
}
