using System;
using System.Collections.Generic;
using System.Linq;
using Game.Content;
using Game.Core;
using Game.Gacha;
using Game.Heroes;
using Game.Save;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Game.UI
{
    /// <summary>Spends gold for a single weighted-random hero pull from the full hero pool.</summary>
    public class SummonScreenController : MonoBehaviour
    {
        [SerializeField] private GameObject root;
        [SerializeField] private TMP_Text resultText;
        [SerializeField] private Button summonButton;
        [SerializeField] private Button backButton;
        [SerializeField] private int summonCost = 50;

        public event Action BackRequested;

        private GameContext _context;
        private SaveService _saveService;
        private List<SummonPoolEntry> _pool;
        private readonly System.Random _rng = new System.Random();

        public void Initialize(GameContext context)
        {
            _saveService = new SaveService(Application.persistentDataPath);
            _pool = context.Content.Heroes.Values
                .Select(h => new SummonPoolEntry { HeroDefinitionId = h.Id, Weight = WeightForRarity(h.Rarity) })
                .ToList();

            summonButton.onClick.AddListener(DoSummon);
            backButton.onClick.AddListener(() => BackRequested?.Invoke());
            root.SetActive(false);
        }

        public void Show(GameContext context)
        {
            _context = context;
            resultText.text = $"Tap Summon to spend {summonCost} gold.";
            root.SetActive(true);
        }

        public void Hide()
        {
            root.SetActive(false);
        }

        private static float WeightForRarity(Rarity rarity) => rarity switch
        {
            Rarity.Common => 60f,
            Rarity.Rare => 28f,
            Rarity.Epic => 10f,
            Rarity.Legendary => 2f,
            _ => 1f
        };

        private void DoSummon()
        {
            if (_context.Save.Gold < summonCost)
            {
                resultText.text = "Not enough gold.";
                return;
            }

            _context.Save.Gold -= summonCost;

            var heroDefId = SummonService.RollOnce(_pool, _rng);
            var heroDef = _context.Content.Heroes[heroDefId];
            var newHero = new HeroInstance(Guid.NewGuid().ToString(), heroDefId);
            _context.Save.Heroes.Add(newHero);

            _saveService.Save(_context.Save);

            resultText.text = $"You summoned {heroDef.Name} ({heroDef.Rarity})!";
        }
    }
}
