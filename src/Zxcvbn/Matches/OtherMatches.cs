using System.Collections.Generic;

namespace Zxcvbn;

/// <summary>A keyboard walk on one of the adjacency graphs (qwerty, azerty, keypad, and so on).</summary>
public sealed class SpatialMatch : Match
{
    /// <inheritdoc/>
    public override string Pattern => "spatial";

    /// <summary>The name of the keyboard graph the walk was found on.</summary>
    public string Graph { get; init; } = string.Empty;

    /// <summary>The number of turns (changes of direction) in the walk.</summary>
    public int Turns { get; init; }

    /// <summary>The number of keys in the walk that required the shift key.</summary>
    public int ShiftedCount { get; init; }
}

/// <summary>A repeated base token, for example <c>aaa</c> or <c>abcabcabc</c>.</summary>
public sealed class RepeatMatch : Match
{
    /// <inheritdoc/>
    public override string Pattern => "repeat";

    /// <summary>The smallest repeated unit, for example <c>abc</c> for <c>abcabcabc</c>.</summary>
    public string BaseToken { get; init; } = string.Empty;

    /// <summary>Number of guesses estimated for a single occurrence of the base token.</summary>
    public double BaseGuesses { get; init; }

    /// <summary>Number of times the base token repeats.</summary>
    public int RepeatCount { get; init; }
}

/// <summary>A monotonic sequence of characters, for example <c>abcdef</c> or <c>9753</c>.</summary>
public sealed class SequenceMatch : Match
{
    /// <inheritdoc/>
    public override string Pattern => "sequence";

    /// <summary>The kind of sequence: <c>lower</c>, <c>upper</c>, <c>digits</c> or <c>unicode</c>.</summary>
    public string SequenceName { get; init; } = string.Empty;

    /// <summary>The size of the character space the sequence is drawn from.</summary>
    public int SequenceSpace { get; init; }

    /// <summary>Whether the sequence is ascending.</summary>
    public bool Ascending { get; init; }
}

/// <summary>A match produced by one of the built-in regular expressions, for example a recent year.</summary>
public sealed class RegexMatch : Match
{
    /// <inheritdoc/>
    public override string Pattern => "regex";

    /// <summary>The name of the regex that matched, for example <c>recentYear</c>.</summary>
    public string RegexName { get; init; } = string.Empty;
}

/// <summary>A date in one of the many recognised formats, with or without separators.</summary>
public sealed class DateMatch : Match
{
    /// <inheritdoc/>
    public override string Pattern => "date";

    /// <summary>The separator character used, or the empty string when there is none.</summary>
    public string Separator { get; init; } = string.Empty;

    /// <summary>The four-digit year.</summary>
    public int Year { get; init; }

    /// <summary>The month (1 to 12).</summary>
    public int Month { get; init; }

    /// <summary>The day (1 to 31).</summary>
    public int Day { get; init; }
}

/// <summary>A separator character used consistently between other tokens.</summary>
public sealed class SeparatorMatch : Match
{
    /// <inheritdoc/>
    public override string Pattern => "separator";
}

/// <summary>A run of consecutive dictionary words, for example <c>oneTwoThree</c>.</summary>
public sealed class WordSequenceMatch : Match
{
    /// <inheritdoc/>
    public override string Pattern => "wordSequence";

    /// <summary>The words that make up the sequence.</summary>
    public IReadOnlyList<string> Words { get; init; } = System.Array.Empty<string>();

    /// <summary>The number of words in the sequence.</summary>
    public int WordCount { get; init; }

    /// <summary>The dominant dictionary name across the words.</summary>
    public string DictionaryName { get; init; } = string.Empty;

    /// <summary>Whether the words appear in ascending rank order.</summary>
    public bool Ascending { get; init; }
}

/// <summary>A fall-back match representing a brute-force search over a span of the password.</summary>
public sealed class BruteforceMatch : Match
{
    /// <inheritdoc/>
    public override string Pattern => "bruteforce";
}
