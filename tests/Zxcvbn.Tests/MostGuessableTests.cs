using System;
using System.Collections.Generic;
using Zxcvbn.Internal;
using Zxcvbn.Internal.Scoring;

namespace Zxcvbn.Tests;

public sealed class MostGuessableTests
{
    private static readonly ZxcvbnConfig Config = new ZxcvbnOptions().Build();
    private static readonly ZxcvbnAnalyzer Analyzer = new();

    [Fact]
    public void OptimalSequence_CoversPasswordContiguously()
    {
        foreach (OracleCase c in OracleFixtures.Large)
        {
            Result r = Analyzer.Evaluate(c.Password);
            if (r.Password.Length == 0)
            {
                Assert.Empty(r.Sequence);
                continue;
            }

            Assert.Equal(0, r.Sequence[0].I);
            Assert.Equal(r.Password.Length - 1, r.Sequence[^1].J);
            for (int i = 1; i < r.Sequence.Count; i += 1)
            {
                Assert.Equal(r.Sequence[i - 1].J + 1, r.Sequence[i].I);
            }
        }
    }

    [Fact]
    public void DictionaryWordChosenOverBruteforce()
    {
        Result r = Analyzer.Evaluate("password");
        Assert.Single(r.Sequence);
        Assert.IsType<DictionaryMatch>(r.Sequence[0]);
        Assert.Equal(3, r.Guesses); // rank-based, not 10^8 bruteforce
    }

    [Fact]
    public void DpPruning_MatchesReferenceDecomposition()
    {
        // Regression for the DP length-penalty pruning: a shorter bruteforce-prefixed cover
        // must win over a longer all-token cover, exactly as zxcvbn-ts decides.
        Result r = Analyzer.Evaluate("admin_password_user");
        Assert.Equal(
            new[] { "bruteforce", "dictionary", "separator", "dictionary" },
            System.Linq.Enumerable.ToArray(System.Linq.Enumerable.Select(r.Sequence, m => m.Pattern)));
        Assert.Equal(13.293849, r.GuessesLog10, 5);
    }

    [Fact]
    public void MinimumGuessCover_IsSelected()
    {
        // Two overlapping candidates over "aa": one cheap dictionary match spanning both,
        // versus two single-character matches. The single spanning match must win.
        var spanning = new DictionaryMatch
        {
            I = 0, J = 1, Token = "aa", MatchedWord = "aa", Rank = 2, DictionaryName = "test",
        };
        var left = new DictionaryMatch
        {
            I = 0, J = 0, Token = "a", MatchedWord = "a", Rank = 500, DictionaryName = "test",
        };
        var right = new DictionaryMatch
        {
            I = 1, J = 1, Token = "a", MatchedWord = "a", Rank = 500, DictionaryName = "test",
        };

        MostGuessableResult withSpanning = MostGuessable.Analyze(Config, "aa", new List<Match> { spanning, left, right });
        MostGuessableResult withoutSpanning = MostGuessable.Analyze(Config, "aa", new List<Match> { left, right });

        Assert.Single(withSpanning.Sequence);
        Assert.True(withSpanning.Guesses < withoutSpanning.Guesses);
    }
}
