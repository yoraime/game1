using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Game.Combat;
using Game.Content;
using Game.Core;
using Game.Heroes;
using Game.Save;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Game.UI
{
    /// <summary>
    /// Runs the deterministic BattleSimulator for the player's active team against a
    /// stage's enemies, then reveals the resulting log one line at a time. The battle
    /// outcome is fully known the instant Show() is called; the coroutine is purely
    /// presentation pacing.
    /// </summary>
    public class BattleScreenController : MonoBehaviour
    {
        [SerializeField] private GameObject root;
        [SerializeField] private TMP_Text stageNameText;
        [SerializeField] private TMP_Text logText;
        [SerializeField] private TMP_Text resultText;
        [SerializeField] private Button continueButton;
        [SerializeField] private float lineDelaySeconds = 0.4f;

        public event Action BattleFinished;

        private GameContext _context;
        private SaveService _saveService;
        private Coroutine _playbackCoroutine;

        public void Initialize(GameContext context)
        {
            _saveService = new SaveService(Application.persistentDataPath);
            continueButton.onClick.AddListener(() => BattleFinished?.Invoke());
            continueButton.gameObject.SetActive(false);
            root.SetActive(false);
        }

        public void Show(GameContext context, string stageId)
        {
            _context = context;
            root.SetActive(true);
            continueButton.gameObject.SetActive(false);
            resultText.text = string.Empty;
            logText.text = string.Empty;

            var stage = context.Content.Stages[stageId];
            stageNameText.text = $"Stage {stage.StageNumber}: {stage.Name}";

            var playerTeam = BuildPlayerTeam(context);
            var enemyTeam = BuildEnemyTeam(context, stage);

            int seed = Environment.TickCount;
            var result = BattleSimulator.Simulate(playerTeam, enemyTeam, seed);

            ApplyRewardsIfWon(context, stage, result);

            if (_playbackCoroutine != null) StopCoroutine(_playbackCoroutine);
            _playbackCoroutine = StartCoroutine(PlaybackLog(result));
        }

        public void Hide()
        {
            if (_playbackCoroutine != null)
            {
                StopCoroutine(_playbackCoroutine);
                _playbackCoroutine = null;
            }
            root.SetActive(false);
        }

        private static List<BattleCombatant> BuildPlayerTeam(GameContext context)
        {
            var team = new List<BattleCombatant>();
            foreach (var instanceId in context.ActiveTeamHeroInstanceIds)
            {
                var hero = context.Save.Heroes.FirstOrDefault(h => h.InstanceId == instanceId);
                if (hero == null) continue;

                var def = context.Content.Heroes[hero.DefinitionId];
                var equipped = context.Inventory.GetEquippedItemDefinitions(hero, context.Content.Items);
                var stats = StatCalculator.Calculate(def, hero.Level, equipped);
                SkillDefinition skill = string.IsNullOrEmpty(def.SkillId) ? null : context.Content.Skills[def.SkillId];

                team.Add(new BattleCombatant(def.Name, BattleSide.Player, stats, skill));
            }
            return team;
        }

        private static List<BattleCombatant> BuildEnemyTeam(GameContext context, StageDefinition stage)
        {
            var team = new List<BattleCombatant>();
            int index = 0;
            foreach (var enemyId in stage.EnemyIds)
            {
                var enemyDef = context.Content.Enemies[enemyId];
                var stats = StatCalculator.FromEnemy(enemyDef);
                SkillDefinition skill = string.IsNullOrEmpty(enemyDef.SkillId) ? null : context.Content.Skills[enemyDef.SkillId];

                team.Add(new BattleCombatant($"{enemyDef.Name} #{++index}", BattleSide.Enemy, stats, skill));
            }
            return team;
        }

        private void ApplyRewardsIfWon(GameContext context, StageDefinition stage, BattleResult result)
        {
            if (!result.PlayerWon) return;

            context.Save.Gold += stage.RewardGold;
            foreach (var instanceId in context.ActiveTeamHeroInstanceIds)
            {
                var hero = context.Save.Heroes.FirstOrDefault(h => h.InstanceId == instanceId);
                hero?.AddExp(stage.RewardExp);
            }

            int stars = 1;
            if (result.SurvivingPlayerHpPercent >= stage.ThreeStarSurvivingHpPercent) stars = 3;
            else if (result.SurvivingPlayerHpPercent >= stage.TwoStarSurvivingHpPercent) stars = 2;

            if (!context.Save.StageStars.TryGetValue(stage.Id, out var bestStars) || stars > bestStars)
            {
                context.Save.StageStars[stage.Id] = stars;
            }

            _saveService.Save(context.Save);
        }

        private IEnumerator PlaybackLog(BattleResult result)
        {
            foreach (var entry in result.Log)
            {
                string verb = entry.WasHeal ? "heals" : "hits";
                string critSuffix = entry.WasCrit ? " (CRIT!)" : string.Empty;
                logText.text += $"[R{entry.Round}] {entry.ActorName} {verb} {entry.TargetName} for {entry.Amount:0}{critSuffix}\n";
                yield return new WaitForSeconds(lineDelaySeconds);
            }

            resultText.text = result.PlayerWon ? "Victory!" : "Defeat...";
            continueButton.gameObject.SetActive(true);
        }
    }
}
