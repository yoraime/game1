using System;
using System.Collections.Generic;
using System.Linq;
using Game.Content;
using Game.Core;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Game.UI
{
    /// <summary>Browses stages one at a time (Next/Prev) and enters battle on the selected one.</summary>
    public class CampaignMapController : MonoBehaviour
    {
        [SerializeField] private GameObject root;
        [SerializeField] private TMP_Text stageNameText;
        [SerializeField] private TMP_Text stageInfoText;
        [SerializeField] private Button nextStageButton;
        [SerializeField] private Button prevStageButton;
        [SerializeField] private Button enterBattleButton;
        [SerializeField] private Button backButton;

        public event Action<string> StageSelected;
        public event Action BackRequested;

        private GameContext _context;
        private List<StageDefinition> _orderedStages;
        private int _index;

        public void Initialize(GameContext context)
        {
            nextStageButton.onClick.AddListener(() => StepStage(1));
            prevStageButton.onClick.AddListener(() => StepStage(-1));
            enterBattleButton.onClick.AddListener(() =>
            {
                var stage = _orderedStages[_index];
                if (IsUnlocked(stage))
                {
                    StageSelected?.Invoke(stage.Id);
                }
            });
            backButton.onClick.AddListener(() => BackRequested?.Invoke());
            root.SetActive(false);
        }

        public void Show(GameContext context)
        {
            _context = context;
            _orderedStages = context.Content.Stages.Values.OrderBy(s => s.StageNumber).ToList();

            _index = 0;
            for (int i = 0; i < _orderedStages.Count; i++)
            {
                int stars = context.Save.StageStars.TryGetValue(_orderedStages[i].Id, out var s) ? s : 0;
                if (stars < 3)
                {
                    _index = i;
                    break;
                }
            }

            Refresh();
            root.SetActive(true);
        }

        public void Hide()
        {
            root.SetActive(false);
        }

        private void StepStage(int direction)
        {
            if (_orderedStages == null || _orderedStages.Count == 0) return;
            _index = (_index + direction + _orderedStages.Count) % _orderedStages.Count;
            Refresh();
        }

        private bool IsUnlocked(StageDefinition stage)
        {
            if (string.IsNullOrEmpty(stage.UnlockRequiresStageId)) return true;
            return _context.Save.StageStars.ContainsKey(stage.UnlockRequiresStageId);
        }

        private void Refresh()
        {
            var stage = _orderedStages[_index];
            bool unlocked = IsUnlocked(stage);
            int stars = _context.Save.StageStars.TryGetValue(stage.Id, out var s) ? s : 0;

            stageNameText.text = $"Stage {stage.StageNumber}: {stage.Name}";
            stageInfoText.text = unlocked
                ? $"Enemies: {stage.EnemyIds.Count}\nBest: {stars} star(s)\nReward: {stage.RewardGold}g / {stage.RewardExp} exp"
                : "Locked - clear the previous stage first.";
            enterBattleButton.interactable = unlocked;
        }
    }
}
