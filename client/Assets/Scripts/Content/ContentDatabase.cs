using System;
using System.Collections.Generic;
using System.Linq;
using Newtonsoft.Json;
using Newtonsoft.Json.Converters;

namespace Game.Content
{
    /// <summary>
    /// Parses and holds all static game content (heroes, items, skills, enemies, stages).
    /// Pure C# with no engine dependency: on the Unity side, the JSON text is read via
    /// Resources.Load/File I/O and handed to LoadFromJson; in tests, the same JSON files
    /// are read directly from disk. This keeps content parsing testable without Unity.
    /// </summary>
    public class ContentDatabase
    {
        public IReadOnlyDictionary<string, HeroDefinition> Heroes { get; }
        public IReadOnlyDictionary<string, ItemDefinition> Items { get; }
        public IReadOnlyDictionary<string, SkillDefinition> Skills { get; }
        public IReadOnlyDictionary<string, EnemyDefinition> Enemies { get; }
        public IReadOnlyDictionary<string, StageDefinition> Stages { get; }

        private ContentDatabase(
            IReadOnlyDictionary<string, HeroDefinition> heroes,
            IReadOnlyDictionary<string, ItemDefinition> items,
            IReadOnlyDictionary<string, SkillDefinition> skills,
            IReadOnlyDictionary<string, EnemyDefinition> enemies,
            IReadOnlyDictionary<string, StageDefinition> stages)
        {
            Heroes = heroes;
            Items = items;
            Skills = skills;
            Enemies = enemies;
            Stages = stages;
        }

        public static ContentDatabase LoadFromJson(
            string heroesJson, string itemsJson, string skillsJson, string enemiesJson, string stagesJson)
        {
            var heroes = Deserialize<HeroDefinition>(heroesJson);
            var items = Deserialize<ItemDefinition>(itemsJson);
            var skills = Deserialize<SkillDefinition>(skillsJson);
            var enemies = Deserialize<EnemyDefinition>(enemiesJson);
            var stages = Deserialize<StageDefinition>(stagesJson);

            var heroesById = ToDictionary(heroes, h => h.Id);
            var itemsById = ToDictionary(items, i => i.Id);
            var skillsById = ToDictionary(skills, s => s.Id);
            var enemiesById = ToDictionary(enemies, e => e.Id);
            var stagesById = ToDictionary(stages, s => s.Id);

            Validate(heroesById, itemsById, skillsById, enemiesById, stagesById);

            return new ContentDatabase(heroesById, itemsById, skillsById, enemiesById, stagesById);
        }

        private static readonly JsonSerializerSettings JsonSettings = new JsonSerializerSettings
        {
            Converters = { new StringEnumConverter() }
        };

        private static List<T> Deserialize<T>(string json)
        {
            var list = JsonConvert.DeserializeObject<List<T>>(json, JsonSettings);
            return list ?? new List<T>();
        }

        private static Dictionary<string, T> ToDictionary<T>(List<T> list, Func<T, string> idSelector)
        {
            var dict = new Dictionary<string, T>();
            foreach (var entry in list)
            {
                var id = idSelector(entry);
                if (string.IsNullOrEmpty(id))
                {
                    throw new ContentValidationException($"{typeof(T).Name} entry has a missing or empty Id.");
                }
                if (!dict.TryAdd(id, entry))
                {
                    throw new ContentValidationException($"Duplicate {typeof(T).Name} Id '{id}'.");
                }
            }
            return dict;
        }

        private static void Validate(
            Dictionary<string, HeroDefinition> heroes,
            Dictionary<string, ItemDefinition> items,
            Dictionary<string, SkillDefinition> skills,
            Dictionary<string, EnemyDefinition> enemies,
            Dictionary<string, StageDefinition> stages)
        {
            foreach (var hero in heroes.Values)
            {
                if (!string.IsNullOrEmpty(hero.SkillId) && !skills.ContainsKey(hero.SkillId))
                {
                    throw new ContentValidationException(
                        $"Hero '{hero.Id}' references unknown SkillId '{hero.SkillId}'.");
                }
            }

            foreach (var enemy in enemies.Values)
            {
                if (!string.IsNullOrEmpty(enemy.SkillId) && !skills.ContainsKey(enemy.SkillId))
                {
                    throw new ContentValidationException(
                        $"Enemy '{enemy.Id}' references unknown SkillId '{enemy.SkillId}'.");
                }
            }

            foreach (var stage in stages.Values)
            {
                if (stage.EnemyIds.Count == 0)
                {
                    throw new ContentValidationException($"Stage '{stage.Id}' has no enemies.");
                }
                foreach (var enemyId in stage.EnemyIds)
                {
                    if (!enemies.ContainsKey(enemyId))
                    {
                        throw new ContentValidationException(
                            $"Stage '{stage.Id}' references unknown EnemyId '{enemyId}'.");
                    }
                }
                if (!string.IsNullOrEmpty(stage.UnlockRequiresStageId) &&
                    !stages.ContainsKey(stage.UnlockRequiresStageId))
                {
                    throw new ContentValidationException(
                        $"Stage '{stage.Id}' has unknown UnlockRequiresStageId '{stage.UnlockRequiresStageId}'.");
                }
            }

            foreach (var item in items.Values)
            {
                if (string.IsNullOrEmpty(item.Id))
                {
                    throw new ContentValidationException("Item entry has a missing Id.");
                }
            }
        }
    }

    public class ContentValidationException : Exception
    {
        public ContentValidationException(string message) : base(message)
        {
        }
    }
}
