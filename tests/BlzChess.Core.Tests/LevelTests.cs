using BlzChess.Core;

namespace BlzChess.Core.Tests;

public class LevelTests
{
    [Fact]
    public void TheLadderRunsFromNobodyToExpertInOrder()
    {
        Assert.Equal(6, Level.All.Count);
        Assert.Equal(
            ["First game", "Learner", "Beginner", "Casual", "Club", "Expert"],
            Level.All.Select(level => level.Name));
        Assert.Equal("First game", Level.Weakest.Name);
        Assert.Equal("Expert", Level.Strongest.Name);
    }

    [Fact(DisplayName = "every level is translated")]
    public void EveryLevelIsTranslated()
    {
        foreach (var level in Level.All)
        {
            Assert.Equal(level.Name, level.NameFor(Language.English));
            Assert.NotEqual(level.Name, level.NameFor(Language.Russian));
            Assert.NotEqual(level.Name, level.NameFor(Language.Polish));
        }
    }

    [Fact]
    public void AStrongerLevelIsNeverWeakerOnAnySetting()
    {
        for (var index = 1; index < Level.All.Count; index++)
        {
            var below = Level.All[index - 1];
            var above = Level.All[index];

            Assert.True(above.SkillLevel >= below.SkillLevel, $"{above.Name} searches less skilfully than {below.Name}");
            Assert.True(above.Depth >= below.Depth, $"{above.Name} searches shallower than {below.Name}");
            Assert.True(above.MoveTimeMs >= below.MoveTimeMs, $"{above.Name} thinks for less time than {below.Name}");
            Assert.True(above.RandomChance <= below.RandomChance, $"{above.Name} plays more randomly than {below.Name}");
        }
    }

    [Fact(DisplayName = "The weakest level often misses the best move")]
    public async Task TheWeakestLevelOftenMissesTheBestMove()
    {
        var bestMove = "e7e5";
        var misses = 0;

        for (var seed = 1; seed <= 5; seed++)
        {
            var session = new GameSession(Level.Weakest, new FakeEngine(bestMove), seed);
            Assert.True(session.TryPlayerMove(new Move(Squares.Index(4, 1), Squares.Index(4, 3)), out _));

            var reply = await session.PlayEngineMoveAsync();

            if (reply is { } move && move.ToUci() != bestMove)
            {
                misses++;
            }
        }

        Assert.True(misses >= 2, $"the weakest level found the engine's move {5 - misses} times out of 5");
    }

    [Fact(DisplayName = "The strongest level plays the engine choice")]
    public async Task TheStrongestLevelPlaysTheEngineChoice()
    {
        var session = new GameSession(Level.Strongest, new FakeEngine("e7e5"), seed: 7);
        Assert.True(session.TryPlayerMove(new Move(Squares.Index(4, 1), Squares.Index(4, 3)), out _));

        var reply = await session.PlayEngineMoveAsync();

        Assert.Equal("e7e5", reply?.ToUci());
    }

    [Fact(DisplayName = "The first game offers no switch for the marks")]
    public void TheFirstGameOffersNoSwitchForTheMarks() => Assert.False(Level.Weakest.OffersMarks);

    [Theory]
    [InlineData("1", "First game")]
    [InlineData("4", "Casual")]
    [InlineData("6", "Expert")]
    public void AStoredLevelIndexComesBackAsThatLevel(string stored, string expected)
    {
        Assert.Equal(expected, Level.FromStored(stored).Name);
    }

    [Theory(DisplayName = "A level that cannot be read is not used")]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    [InlineData("casual")]
    [InlineData("0")]
    [InlineData("-1")]
    [InlineData("99")]
    [InlineData("4.5")]
    public void ALevelThatCannotBeReadIsNotUsed(string? stored)
    {
        Assert.Equal("First game", Level.FromStored(stored).Name);
    }
}