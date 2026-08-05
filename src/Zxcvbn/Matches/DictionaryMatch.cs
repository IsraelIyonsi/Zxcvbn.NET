using System.Collections.Generic;

namespace Zxcvbn;

/// <summary>A single l33t substitution, for example <c>@ -&gt; a</c>.</summary>
public sealed class L33tSubstitution
{
    /// <summary>The plain letter, for example <c>a</c>.</summary>
    public string Letter { get; init; } = string.Empty;

    /// <summary>The substituted characters, for example <c>@</c>.</summary>
    public string Substitution { get; init; } = string.Empty;
}

/// <summary>A word found in one of the ranked dictionaries, possibly reversed or l33t-substituted.</summary>
public sealed class DictionaryMatch : Match
{
    /// <inheritdoc/>
    public override string Pattern => "dictionary";

    /// <summary>The dictionary word that was matched, lower-cased and un-substituted.</summary>
    public string MatchedWord { get; init; } = string.Empty;

    /// <summary>1-based frequency rank of the word within its dictionary.</summary>
    public int Rank { get; init; }

    /// <summary>The name of the dictionary the word came from, for example <c>passwords-common</c>.</summary>
    public string DictionaryName { get; init; } = string.Empty;

    /// <summary>Whether the word was matched against the reversed password.</summary>
    public bool Reversed { get; init; }

    /// <summary>Whether the word was matched after undoing l33t substitutions.</summary>
    public bool L33t { get; init; }

    /// <summary>The l33t substitutions applied, when <see cref="L33t"/> is true.</summary>
    public IReadOnlyList<L33tSubstitution> Subs { get; init; } = System.Array.Empty<L33tSubstitution>();

    /// <summary>Human-readable description of the l33t substitutions, when <see cref="L33t"/> is true.</summary>
    public string SubDisplay { get; init; } = string.Empty;

    /// <summary>The Levenshtein distance to the matched word, when Levenshtein matching is enabled and used.</summary>
    public int? LevenshteinDistance { get; init; }

    /// <summary>The dictionary entry a Levenshtein match resolved to, when applicable.</summary>
    public string? LevenshteinDistanceEntry { get; init; }

    internal double BaseGuesses { get; set; }
    internal double UppercaseVariations { get; set; }
    internal double L33tVariations { get; set; }
}
