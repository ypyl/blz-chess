using BlzChess.Core;

namespace BlzChess.Core.Tests;

/// <summary>
/// The piece names in every form the page needs them. Polish and Russian agree gender with the
/// piece, so the tray and the taken sentence are pinned per piece rather than left to a template.
/// </summary>
public class PieceWordsTests
{
    private static IEnumerable<Piece> Pieces() =>
        from color in new[] { Color.White, Color.Black }
        from type in Enum.GetValues<PieceType>()
        select new Piece(color, type);

    [Fact(DisplayName = "every piece is translated")]
    public void EveryPieceIsTranslated()
    {
        foreach (var piece in Pieces())
        {
            foreach (var language in Languages.All)
            {
                Assert.False(string.IsNullOrWhiteSpace(PieceWords.Name(piece.Type, language)), $"{piece.Type} in {language}");
                Assert.False(string.IsNullOrWhiteSpace(PieceWords.Sentence(piece.Type, language)), $"{piece.Type} in a sentence in {language}");
                Assert.False(string.IsNullOrWhiteSpace(PieceWords.Alt(piece, language)), $"{piece} in {language}");
                Assert.False(string.IsNullOrWhiteSpace(PieceWords.Tray(piece, promoted: false, language)), $"{piece} on a tray in {language}");
                Assert.False(string.IsNullOrWhiteSpace(PieceWords.Tray(piece, promoted: true, language)), $"{piece} promoted in {language}");
                Assert.False(string.IsNullOrWhiteSpace(PieceWords.Taken(piece.Type, language)), $"{piece.Type} taken in {language}");
            }
        }
    }

    [Fact]
    public void TheEnglishNamesStillReadTheSame()
    {
        Assert.Equal("white knight", PieceFiles.AltText(new Piece(Color.White, PieceType.Knight)));
        Assert.Equal("a white knight", PieceWords.Tray(new Piece(Color.White, PieceType.Knight), false, Language.English));
        Assert.Equal("a promoted white queen", PieceWords.Tray(new Piece(Color.White, PieceType.Queen), true, Language.English));
        Assert.Equal("Knight taken", PieceWords.Taken(PieceType.Knight, Language.English));
        Assert.Equal("Your knight cannot go there.", PageWords.Format(Phrase.CannotGoThere, Language.English, PieceWords.Sentence(PieceType.Knight, Language.English)));
    }

    [Fact]
    public void APromotedPieceSaysSoInEveryLanguage()
    {
        var queen = new Piece(Color.White, PieceType.Queen);

        Assert.Contains("promoted", PieceWords.Tray(queen, promoted: true, Language.English));
        Assert.Contains("после превращения", PieceWords.Tray(queen, promoted: true, Language.Russian));
        Assert.Contains("po promocji", PieceWords.Tray(queen, promoted: true, Language.Polish));
    }

    [Fact]
    public void APieceTakenAgreesWithItself()
    {
        Assert.Equal("Knight taken", PieceWords.Taken(PieceType.Knight, Language.English));
        Assert.Equal("Конь взят", PieceWords.Taken(PieceType.Knight, Language.Russian));
        Assert.Equal("Ладья взята", PieceWords.Taken(PieceType.Rook, Language.Russian));
        Assert.Equal("Пешка взята", PieceWords.Taken(PieceType.Pawn, Language.Russian));
        Assert.Equal("Skoczek zabrany", PieceWords.Taken(PieceType.Knight, Language.Polish));
        Assert.Equal("Wieża zabrana", PieceWords.Taken(PieceType.Rook, Language.Polish));
    }
}