using System;
using System.IO;
using Game.Heroes;
using Game.Save;

namespace Game.Core.Tests
{
    public class SaveServiceTests : IDisposable
    {
        private readonly string _tempDir;

        public SaveServiceTests()
        {
            _tempDir = Path.Combine(Path.GetTempPath(), "game1-save-tests-" + Guid.NewGuid());
        }

        public void Dispose()
        {
            if (Directory.Exists(_tempDir))
            {
                Directory.Delete(_tempDir, recursive: true);
            }
        }

        [Fact]
        public void SaveThenLoad_RoundTripsData()
        {
            var service = new SaveService(_tempDir);
            var data = new SaveData { Gold = 250 };
            data.Heroes.Add(new HeroInstance("h1", "hero_ember") { Level = 5, Exp = 30 });

            service.Save(data);
            var loaded = service.Load();

            Assert.NotNull(loaded);
            Assert.Equal(250, loaded.Gold);
            Assert.Single(loaded.Heroes);
            Assert.Equal("hero_ember", loaded.Heroes[0].DefinitionId);
            Assert.Equal(5, loaded.Heroes[0].Level);
        }

        [Fact]
        public void Load_WithNoExistingFile_ReturnsNull()
        {
            var service = new SaveService(_tempDir);

            Assert.False(service.SaveExists);
            Assert.Null(service.Load());
        }
    }
}
