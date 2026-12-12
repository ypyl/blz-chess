namespace BlzChess.Core;

/// <summary>
/// The languages the page can be shown in. An enum rather than a record because it is an
/// optional parameter's default: a call that does not name a language gets English, and
/// <see cref="Language.English"/> is a compile-time constant that allows it.
/// </summary>
public enum Language
{
    English,
    Russian,
    Polish,
}