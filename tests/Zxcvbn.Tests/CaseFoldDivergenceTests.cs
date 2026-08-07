using System.Linq;

namespace Zxcvbn.Tests;

// Pinned regression for the one documented divergence from zxcvbn-ts 4.1.2.
//
// A few Unicode characters change string length when case-folded: 'İ' (U+0130), the
// ligatures U+FB00..U+FB06 (ﬀ ﬁ ﬂ ﬃ ﬄ ﬅ ﬆ), 'ŉ' (U+0149) and 'ẞ' (U+1E9E). JavaScript's
// toLowerCase/toUpperCase expand these, which desynchronises zxcvbn-ts's own dictionary,
// reverse and word-sequence index mapping and makes it wildly UNDER-estimate such passwords
// (for example it scores "dragonİnogard", a 13-character password, as guesses=3). .NET's
// invariant case-fold keeps the characters length 1, so the port keeps its indices aligned and
// scores these inputs sensibly. The port therefore intentionally does NOT reproduce the
// reference's index-corruption bug, and on these contrived word + length-changing-char + word
// inputs it rates marginally stronger than the buggy reference.
//
// This test freezes the port's current behavior so it cannot silently worsen. It is NOT a
// parity assertion against zxcvbn-ts; the divergence is deliberate and documented in the README.
public sealed class CaseFoldDivergenceTests
{
    private const double GuessesRelativeTolerance = 1e-9;

    private static readonly ZxcvbnAnalyzer Analyzer = new();

    public sealed record DivergentCase(
        string Password,
        int Score,
        double Guesses,
        string[] Patterns);

    public static readonly DivergentCase[] Cases =
    {
        new("dragonİnogard", 3, 100165000d, new[] { "dictionary", "bruteforce", "dictionary" }),
        new("summerİremmus", 3, 100165000d, new[] { "dictionary", "bruteforce", "dictionary" }),
        new("İsummer123", 3, 100165000d, new[] { "bruteforce", "dictionary", "sequence" }),
        new("İcoffee123", 3, 100587400d, new[] { "bruteforce", "dictionary", "sequence" }),
        new("monkeyİyeknom", 3, 100165000d, new[] { "dictionary", "bruteforce", "dictionary" }),
        new("ﬀpassword", 1, 11100d, new[] { "bruteforce", "dictionary" }),
    };

    public static TheoryData<int> CaseIndices()
    {
        var data = new TheoryData<int>();
        for (int i = 0; i < Cases.Length; i += 1)
        {
            data.Add(i);
        }

        return data;
    }

    [Theory]
    [MemberData(nameof(CaseIndices))]
    public void PortScoresDivergentInputsAsPinned(int index)
    {
        DivergentCase expected = Cases[index];

        Result result = Analyzer.Evaluate(expected.Password); // must not throw

        Assert.InRange(result.Score, 0, 4);
        Assert.Equal(expected.Score, result.Score);

        double guessesDiff = System.Math.Abs(result.Guesses - expected.Guesses);
        Assert.True(
            guessesDiff <= expected.Guesses * GuessesRelativeTolerance,
            $"guesses for '{expected.Password}': pinned {expected.Guesses}, got {result.Guesses}");

        Assert.Equal(expected.Patterns, result.Sequence.Select(m => m.Pattern).ToArray());
    }
}
