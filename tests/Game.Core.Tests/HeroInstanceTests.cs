using Game.Heroes;

namespace Game.Core.Tests
{
    public class HeroInstanceTests
    {
        [Fact]
        public void AddExp_BelowThreshold_DoesNotLevelUp()
        {
            var hero = new HeroInstance("i1", "h1");

            int levelsGained = hero.AddExp(50); // needs 100 for level 1->2

            Assert.Equal(0, levelsGained);
            Assert.Equal(1, hero.Level);
            Assert.Equal(50, hero.Exp);
        }

        [Fact]
        public void AddExp_ExactlyAtThreshold_LevelsUpAndResetsExp()
        {
            var hero = new HeroInstance("i1", "h1");

            int levelsGained = hero.AddExp(100);

            Assert.Equal(1, levelsGained);
            Assert.Equal(2, hero.Level);
            Assert.Equal(0, hero.Exp);
        }

        [Fact]
        public void AddExp_LargeAmount_CanLevelUpMultipleTimes()
        {
            var hero = new HeroInstance("i1", "h1");

            // Level 1->2 costs 100, level 2->3 costs 200: 100+200=300 exactly clears two levels.
            int levelsGained = hero.AddExp(300);

            Assert.Equal(2, levelsGained);
            Assert.Equal(3, hero.Level);
            Assert.Equal(0, hero.Exp);
        }

        [Fact]
        public void AddExp_StopsAtMaxLevel()
        {
            var hero = new HeroInstance("i1", "h1") { Level = 60 };

            hero.AddExp(1_000_000, maxLevel: 60);

            Assert.Equal(60, hero.Level);
        }
    }
}
