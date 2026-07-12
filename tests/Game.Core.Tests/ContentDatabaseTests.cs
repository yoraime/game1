using System.Collections.Generic;
using Game.Content;

namespace Game.Core.Tests
{
    public class ContentDatabaseTests
    {
        private static ContentDatabase LoadRealContent()
        {
            return ContentDatabase.LoadFromJson(
                TestPaths.ReadContentFile("heroes.json"),
                TestPaths.ReadContentFile("items.json"),
                TestPaths.ReadContentFile("skills.json"),
                TestPaths.ReadContentFile("enemies.json"),
                TestPaths.ReadContentFile("stages.json"));
        }

        [Fact]
        public void RealContentFiles_LoadWithoutError()
        {
            var db = LoadRealContent();

            Assert.NotEmpty(db.Heroes);
            Assert.NotEmpty(db.Items);
            Assert.NotEmpty(db.Skills);
            Assert.NotEmpty(db.Enemies);
            Assert.NotEmpty(db.Stages);
        }

        [Fact]
        public void EveryHeroSkillId_ResolvesToASkill()
        {
            var db = LoadRealContent();
            foreach (var hero in db.Heroes.Values)
            {
                if (!string.IsNullOrEmpty(hero.SkillId))
                {
                    Assert.True(db.Skills.ContainsKey(hero.SkillId), $"{hero.Id} -> {hero.SkillId}");
                }
            }
        }

        [Fact]
        public void EveryEnemySkillId_ResolvesToASkill()
        {
            var db = LoadRealContent();
            foreach (var enemy in db.Enemies.Values)
            {
                if (!string.IsNullOrEmpty(enemy.SkillId))
                {
                    Assert.True(db.Skills.ContainsKey(enemy.SkillId), $"{enemy.Id} -> {enemy.SkillId}");
                }
            }
        }

        [Fact]
        public void EveryStageEnemyId_ResolvesToAnEnemy()
        {
            var db = LoadRealContent();
            foreach (var stage in db.Stages.Values)
            {
                foreach (var enemyId in stage.EnemyIds)
                {
                    Assert.True(db.Enemies.ContainsKey(enemyId), $"{stage.Id} -> {enemyId}");
                }
            }
        }

        [Fact]
        public void StageUnlockChain_HasNoCycles()
        {
            var db = LoadRealContent();
            foreach (var stage in db.Stages.Values)
            {
                var visited = new HashSet<string>();
                var current = stage;
                while (!string.IsNullOrEmpty(current.UnlockRequiresStageId))
                {
                    Assert.True(visited.Add(current.Id), $"Cycle detected involving stage '{current.Id}'.");
                    current = db.Stages[current.UnlockRequiresStageId];
                }
            }
        }

        [Fact]
        public void DuplicateHeroId_ThrowsContentValidationException()
        {
            const string dupHeroesJson = @"[
                { ""Id"": ""h1"", ""Name"": ""A"", ""Rarity"": ""Common"" },
                { ""Id"": ""h1"", ""Name"": ""B"", ""Rarity"": ""Common"" }
            ]";

            Assert.Throws<ContentValidationException>(() =>
                ContentDatabase.LoadFromJson(dupHeroesJson, "[]", "[]", "[]", "[]"));
        }

        [Fact]
        public void StageReferencingUnknownEnemy_ThrowsContentValidationException()
        {
            const string stagesJson = @"[
                { ""Id"": ""s1"", ""Name"": ""S"", ""StageNumber"": 1, ""EnemyIds"": [""does_not_exist""] }
            ]";

            Assert.Throws<ContentValidationException>(() =>
                ContentDatabase.LoadFromJson("[]", "[]", "[]", "[]", stagesJson));
        }
    }
}
