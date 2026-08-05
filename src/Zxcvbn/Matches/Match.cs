namespace Zxcvbn;

/// <summary>
/// A single pattern found within a password by one of the matchers. The optimal,
/// non-overlapping sequence of matches that covers the whole password is exposed on
/// <see cref="Result.Sequence"/>.
/// </summary>
public abstract class Match
{
    /// <summary>The pattern name, for example <c>dictionary</c>, <c>spatial</c> or <c>bruteforce</c>.</summary>
    public abstract string Pattern { get; }

    /// <summary>
    /// Start index of the match within the password, inclusive. Indices are UTF-16 code-unit
    /// offsets (as in JavaScript), so a character outside the Basic Multilingual Plane counts as
    /// two units; account for this if you slice the password for UI highlighting.
    /// </summary>
    public int I { get; init; }

    /// <summary>
    /// End index of the match within the password, inclusive. Indices are UTF-16 code-unit
    /// offsets; see <see cref="I"/>.
    /// </summary>
    public int J { get; init; }

    /// <summary>The matched substring of the password.</summary>
    public string Token { get; init; } = string.Empty;

    /// <summary>Estimated number of guesses needed to crack this match in isolation.</summary>
    public double Guesses { get; internal set; }

    /// <summary>Base-10 logarithm of <see cref="Guesses"/>.</summary>
    public double GuessesLog10 { get; internal set; }

    // Whether the guess estimate has been computed and cached on this instance.
    internal bool GuessesComputed { get; set; }
}
