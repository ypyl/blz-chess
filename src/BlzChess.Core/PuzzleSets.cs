namespace BlzChess.Core;

/// <summary>
/// The sets a level's puzzles come in. The first set is the slice the app carries; the ones after
/// it are files beside the app, numbered from 02 and named for the level. The name is the only
/// thing the app publishes about a set, so it is built here rather than on the page: the build
/// script writes what this reads, and a test holds the two together.
/// </summary>
public static class PuzzleSets
{
    /// <summary>How many puzzles a set holds. The carried slice and every set after it are this size.</summary>
    public const int Size = 300;

    /// <summary>The set the app carries. It has no file of its own.</summary>
    public const int First = 1;

    /// <summary>
    /// The most sets a level can have. A bound so a host that answers with something the app did
    /// not expect cannot keep the page asking. It sits far past what a release publishes.
    /// </summary>
    public const int Most = 16;

    /// <summary>What came back when the page asked for one set of one level.</summary>
    /// <param name="Book">The set, or nothing when the address has no such set.</param>
    /// <param name="Reached">True when an answer came back at all. False is a page that could not ask.</param>
    public readonly record struct Answer(PuzzleBook? Book, bool Reached)
    {
        /// <summary>An answer that arrived with a set in it.</summary>
        public static Answer With(PuzzleBook book) => new(book, Reached: true);

        /// <summary>An answer that arrived and said there is no such set.</summary>
        public static Answer None => new(null, Reached: true);

        /// <summary>No answer: the address could not be reached.</summary>
        public static Answer Unreachable => new(null, Reached: false);
    }

    /// <summary>What asking for another set did.</summary>
    public enum Renewal
    {
        /// <summary>A set arrived with a puzzle the player has not solved, and it is on the board.</summary>
        Brought,

        /// <summary>The address answered, and it has no set this player has not already solved.</summary>
        NothingMore,

        /// <summary>No answer. The puzzles in hand still work.</summary>
        Unreachable,
    }

    /// <summary>The name a level goes by in a file name: its own name, lowercased, spaces to dashes.</summary>
    public static string Slug(Level level)
    {
        ArgumentNullException.ThrowIfNull(level);
        return level.Name.Replace(' ', '-').ToLowerInvariant();
    }

    /// <summary>
    /// Where <paramref name="set"/> of <paramref name="level"/> sits, relative to the page. It
    /// carries the level and the set and nothing else: no player, no position, no query.
    /// </summary>
    public static string PathOf(Level level, int set)
    {
        ArgumentNullException.ThrowIfNull(level);
        ArgumentOutOfRangeException.ThrowIfLessThan(set, First + 1);
        ArgumentOutOfRangeException.ThrowIfGreaterThan(set, Most);
        return $"puzzles/{Slug(level)}-set{set:00}.csv";
    }
}