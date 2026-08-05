using System;
using System.Collections.Generic;
using System.Linq;

namespace Zxcvbn.Tests;

public sealed class ParityTests
{
    private const double Log10Tolerance = 1e-6;

    private static readonly ZxcvbnAnalyzer Analyzer = new();

    public static IEnumerable<object[]> MainCases() =>
        Enumerable.Range(0, OracleFixtures.Main.Count).Select(i => new object[] { i });

    public static IEnumerable<object[]> UserInputCases() =>
        Enumerable.Range(0, OracleFixtures.UserInputs.Count).Select(i => new object[] { i });

    [Theory]
    [MemberData(nameof(MainCases))]
    public void MatchesOracle(int index)
    {
        OracleCase expected = OracleFixtures.Main[index];
        Result actual = Analyzer.Evaluate(expected.Password);
        AssertParity(expected, actual);
    }

    [Theory]
    [MemberData(nameof(UserInputCases))]
    public void MatchesOracleWithUserInputs(int index)
    {
        OracleCase expected = OracleFixtures.UserInputs[index];
        Result actual = Analyzer.Evaluate(expected.Password, expected.UserInputs);
        AssertParity(expected, actual);
    }

    private static void AssertParity(OracleCase expected, Result actual)
    {
        Assert.Equal(expected.Score, actual.Score);

        double logDiff = Math.Abs(expected.GuessesLog10 - actual.GuessesLog10);
        Assert.True(
            logDiff <= Log10Tolerance,
            $"guessesLog10 diff {logDiff} exceeds tolerance for '{expected.Password}' " +
            $"(expected {expected.GuessesLog10}, actual {actual.GuessesLog10})");

        Assert.Equal(expected.Sequence.Count, actual.Sequence.Count);
        for (int i = 0; i < expected.Sequence.Count; i += 1)
        {
            OracleSequenceEntry e = expected.Sequence[i];
            Match a = actual.Sequence[i];
            Assert.Equal(e.Pattern, a.Pattern);
            Assert.Equal(e.I, a.I);
            Assert.Equal(e.J, a.J);
            Assert.Equal(e.Token, a.Token);
        }

        Assert.Equal(expected.Feedback.Warning, actual.Feedback.Warning);
        Assert.Equal(expected.Feedback.Suggestions, actual.Feedback.Suggestions.ToList());
    }

    [Fact]
    public void ParitySummaryIsExact()
    {
        int total = 0;
        int scoreMatches = 0;
        int sequenceMatches = 0;
        double maxLogDiff = 0;
        var failures = new List<string>();

        foreach (OracleCase expected in OracleFixtures.Main.Concat(OracleFixtures.UserInputs))
        {
            total += 1;
            Result actual = Analyzer.Evaluate(expected.Password, expected.UserInputs);
            if (expected.Score == actual.Score)
            {
                scoreMatches += 1;
            }
            else
            {
                failures.Add($"score '{expected.Password}': expected {expected.Score}, got {actual.Score}");
            }

            bool seqOk = expected.Sequence.Count == actual.Sequence.Count &&
                expected.Sequence.Zip(actual.Sequence).All(pair =>
                    pair.First.Pattern == pair.Second.Pattern &&
                    pair.First.I == pair.Second.I &&
                    pair.First.J == pair.Second.J &&
                    pair.First.Token == pair.Second.Token);
            if (seqOk)
            {
                sequenceMatches += 1;
            }

            maxLogDiff = Math.Max(maxLogDiff, Math.Abs(expected.GuessesLog10 - actual.GuessesLog10));
        }

        // Surfaced in the test output for the parity report.
        Console.WriteLine($"Parity: {total} cases, score {scoreMatches}/{total}, " +
            $"sequence {sequenceMatches}/{total}, max log10 diff {maxLogDiff:E3}");

        Assert.Empty(failures);
        Assert.Equal(total, scoreMatches);
        Assert.Equal(total, sequenceMatches);
        Assert.True(maxLogDiff <= Log10Tolerance);
    }
}
