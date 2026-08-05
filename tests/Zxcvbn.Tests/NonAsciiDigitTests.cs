using System.Collections.Generic;
using System.Linq;

namespace Zxcvbn.Tests;

// Regression for the adversarial crash: non-ASCII digit runs (full-width, Arabic-Indic,
// Persian, Devanagari, Bengali, Thai, N'Ko, and dictionary + native-digit combinations)
// must never reach a throwing parse and must score exactly as zxcvbn-ts, whose JavaScript
// \d is ASCII-only.
public sealed class NonAsciiDigitTests
{
    private const double Log10Tolerance = 1e-6;

    private static readonly ZxcvbnAnalyzer Analyzer = new();

    public static IEnumerable<object[]> Cases() =>
        Enumerable.Range(0, OracleFixtures.NonAscii.Count).Select(i => new object[] { i });

    [Theory]
    [MemberData(nameof(Cases))]
    public void NonAsciiDigits_DoNotThrowAndMatchOracle(int index)
    {
        OracleCase expected = OracleFixtures.NonAscii[index];

        Result result = Analyzer.Evaluate(expected.Password); // must not throw

        Assert.Equal(expected.Score, result.Score);
        Assert.True(
            System.Math.Abs(expected.GuessesLog10 - result.GuessesLog10) <= Log10Tolerance,
            $"guessesLog10 diff for '{expected.Password}': expected {expected.GuessesLog10}, got {result.GuessesLog10}");
        Assert.Equal(
            expected.Sequence.Select(s => s.Pattern),
            result.Sequence.Select(m => m.Pattern));
    }
}
