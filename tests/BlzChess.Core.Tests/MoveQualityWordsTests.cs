using BlzChess.Core;

namespace BlzChess.Core.Tests;

/// <summary>
/// The words under the board that say what a mark means. A legend that is missing a mark,
/// or that gives two marks the same word, explains nothing, so both are pinned here rather
/// than checked by eye.
/// </summary>
public class MoveQualityWordsTests
{
    [Fact(DisplayName = "Every mark has a word")]
    public void EveryMarkHasAWord()
    {
        Assert.Equal(4, MoveQualityWords.All.Count);

        foreach (var quality in MoveQualityWords.All)
        {
            Assert.False(string.IsNullOrWhiteSpace(MoveQualityWords.Of(quality)), $"{quality} has no word");
        }
    }

    [Fact(DisplayName = "The four words are different from one another")]
    public void TheFourWordsAreDifferentFromOneAnother()
    {
        var words = MoveQualityWords.All.Select(MoveQualityWords.Of).ToList();

        Assert.Equal(words.Count, words.Distinct(StringComparer.Ordinal).Count());
    }
}