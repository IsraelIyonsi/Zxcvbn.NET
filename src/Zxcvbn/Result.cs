using System.Collections.Generic;

namespace Zxcvbn;

/// <summary>
/// The outcome of estimating a password's strength. Mirrors the shape returned by
/// zxcvbn-ts.
/// </summary>
public sealed class Result
{
    /// <summary>The password that was evaluated (after the length cap has been applied).</summary>
    public string Password { get; init; } = string.Empty;

    /// <summary>Estimated number of guesses needed to crack the password.</summary>
    public double Guesses { get; init; }

    /// <summary>Base-10 logarithm of <see cref="Guesses"/>.</summary>
    public double GuessesLog10 { get; init; }

    /// <summary>
    /// Strength score from 0 (too guessable) to 4 (very unguessable), using the standard
    /// zxcvbn thresholds of 1e3, 1e6, 1e8 and 1e10 guesses.
    /// </summary>
    public int Score { get; init; }

    /// <summary>Estimated crack time in seconds under four attack scenarios.</summary>
    public CrackTimesSeconds CrackTimesSeconds { get; init; }

    /// <summary>Human-readable crack-time estimates under four attack scenarios.</summary>
    public CrackTimesDisplay CrackTimesDisplay { get; init; }

    /// <summary>The optimal, non-overlapping sequence of matches that covers the password.</summary>
    public IReadOnlyList<Match> Sequence { get; init; } = System.Array.Empty<Match>();

    /// <summary>Warning and suggestions for improving a weak password.</summary>
    public Feedback Feedback { get; init; } = new();

    /// <summary>Wall-clock time spent evaluating the password, in milliseconds.</summary>
    public long CalcTimeMs { get; init; }
}
