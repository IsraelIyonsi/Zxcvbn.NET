using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

namespace Zxcvbn.Tests;

public sealed class LargeCorpusParityTests
{
    private const double Log10Tolerance = 1e-6;

    private static readonly ZxcvbnAnalyzer Analyzer = new();

    [Fact]
    public void LargeCorpusMatchesOracleExactly()
    {
        int total = 0;
        int scoreMatches = 0;
        int sequenceMatches = 0;
        int patternTypeMatches = 0;
        double maxLogDiff = 0;
        string worstPassword = string.Empty;
        var scoreFailures = new List<string>();
        var sequenceFailures = new List<string>();

        foreach (OracleCase expected in OracleFixtures.Large)
        {
            total += 1;
            Result actual = Analyzer.Evaluate(expected.Password);

            if (expected.Score == actual.Score)
            {
                scoreMatches += 1;
            }
            else if (scoreFailures.Count < 20)
            {
                scoreFailures.Add($"'{expected.Password}': expected {expected.Score}, got {actual.Score}");
            }

            bool patternsOk = expected.Sequence.Count == actual.Sequence.Count &&
                expected.Sequence.Zip(actual.Sequence).All(p => p.First.Pattern == p.Second.Pattern);
            if (patternsOk)
            {
                patternTypeMatches += 1;
            }

            bool seqOk = expected.Sequence.Count == actual.Sequence.Count &&
                expected.Sequence.Zip(actual.Sequence).All(p =>
                    p.First.Pattern == p.Second.Pattern &&
                    p.First.I == p.Second.I &&
                    p.First.J == p.Second.J &&
                    p.First.Token == p.Second.Token);
            if (seqOk)
            {
                sequenceMatches += 1;
            }
            else if (sequenceFailures.Count < 20)
            {
                sequenceFailures.Add($"'{expected.Password}': expected [{string.Join(",", expected.Sequence.Select(s => s.Pattern))}] " +
                    $"got [{string.Join(",", actual.Sequence.Select(s => s.Pattern))}]");
            }

            double logDiff = Math.Abs(expected.GuessesLog10 - actual.GuessesLog10);
            if (logDiff > maxLogDiff)
            {
                maxLogDiff = logDiff;
                worstPassword = expected.Password;
            }
        }

        string stats =
            $"large-corpus parity\n" +
            $"total={total}\n" +
            $"scoreExact={scoreMatches}/{total} ({100.0 * scoreMatches / total:F2}%)\n" +
            $"sequenceExact={sequenceMatches}/{total} ({100.0 * sequenceMatches / total:F2}%)\n" +
            $"patternTypesExact={patternTypeMatches}/{total} ({100.0 * patternTypeMatches / total:F2}%)\n" +
            $"maxLog10Diff={maxLogDiff:E4} (worst: '{worstPassword}')\n";
        File.WriteAllText(Path.Combine(AppContext.BaseDirectory, "parity-stats.txt"), stats);

        Assert.True(scoreFailures.Count == 0, "score mismatches:\n" + string.Join("\n", scoreFailures));
        Assert.True(sequenceFailures.Count == 0, "sequence mismatches:\n" + string.Join("\n", sequenceFailures));
        Assert.Equal(total, scoreMatches);
        Assert.Equal(total, sequenceMatches);
        Assert.True(maxLogDiff <= Log10Tolerance, $"max log10 diff {maxLogDiff} for '{worstPassword}'");
    }
}
