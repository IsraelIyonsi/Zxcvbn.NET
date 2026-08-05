using System.Collections.Generic;
using System.Linq;
using Zxcvbn.Internal;
using Zxcvbn.Internal.Matching;

namespace Zxcvbn.Tests;

public sealed class MatcherTests
{
    private static readonly ZxcvbnConfig Config = new ZxcvbnOptions().Build();

    [Fact]
    public void Dictionary_FindsCommonPassword()
    {
        List<DictionaryMatch> matches = new DictionaryMatcher(Config).Match("password", null);
        DictionaryMatch full = matches.First(m => m.I == 0 && m.J == 7 && m.DictionaryName.Contains("passwords"));
        Assert.Equal("password", full.MatchedWord);
        Assert.False(full.Reversed);
        Assert.False(full.L33t);
    }

    [Fact]
    public void Reverse_FindsReversedWord()
    {
        List<DictionaryMatch> matches = new ReverseMatcher(Config).Match("drowssap", null);
        Assert.Contains(matches, m => m.Reversed && m.MatchedWord == "password" && m.Token == "drowssap");
    }

    [Fact]
    public void L33t_UndoesSubstitutions()
    {
        List<DictionaryMatch> matches = new L33tMatcher(Config).Match("p@ssw0rd", null);
        DictionaryMatch match = matches.First(m => m.Token == "p@ssw0rd" && m.MatchedWord == "password");
        Assert.True(match.L33t);
        Assert.Contains(match.Subs, s => s is { Letter: "a", Substitution: "@" });
        Assert.Contains(match.Subs, s => s is { Letter: "o", Substitution: "0" });
    }

    [Fact]
    public void L33t_SingleCharTokensAreFiltered()
    {
        // '4' alone (for 'a') must not produce a length-1 l33t match.
        List<DictionaryMatch> matches = new L33tMatcher(Config).Match("4", null);
        Assert.Empty(matches);
    }

    [Theory]
    [InlineData("qwerty", "qwerty")]
    [InlineData("zxcvbn", "qwerty")]
    public void Spatial_FindsKeyboardWalk(string password, string expectedGraph)
    {
        List<Match> matches = new SpatialMatcher(Config).Match(password);
        Assert.Contains(matches, m => m is SpatialMatch s && s.Graph == expectedGraph && s.Token == password);
    }

    [Fact]
    public void Spatial_CountsTurnsAndShifts()
    {
        SpatialMatch match = new SpatialMatcher(Config).Match("qwerty").OfType<SpatialMatch>().First(m => m.Token == "qwerty");
        Assert.Equal(1, match.Turns);
        Assert.Equal(0, match.ShiftedCount);
    }

    [Theory]
    [InlineData("aaaa", "a", 4)]
    [InlineData("abcabcabc", "abc", 3)]
    [InlineData("abababab", "ab", 4)]
    public void Repeat_FindsBaseTokenAndCount(string password, string baseToken, int count)
    {
        List<Match> matches = new OmniMatcher(Config).Match(password);
        RepeatMatch match = matches.OfType<RepeatMatch>().Single(m => m.I == 0 && m.J == password.Length - 1);
        Assert.Equal(baseToken, match.BaseToken);
        Assert.Equal(count, match.RepeatCount);
    }

    [Theory]
    [InlineData("abcdef", true, "lower")]
    [InlineData("6543", false, "digits")]
    [InlineData("ABCDEF", true, "upper")]
    public void Sequence_DetectsMonotonicRuns(string password, bool ascending, string name)
    {
        SequenceMatch match = new SequenceMatcher().Match(password).OfType<SequenceMatch>()
            .Single(m => m.I == 0 && m.J == password.Length - 1);
        Assert.Equal(ascending, match.Ascending);
        Assert.Equal(name, match.SequenceName);
    }

    [Fact]
    public void Regex_FindsRecentYear()
    {
        RegexMatch match = new RegexMatcher().Match("born in 1998 somewhere").OfType<RegexMatch>().Single();
        Assert.Equal("recentYear", match.RegexName);
        Assert.Equal("1998", match.Token);
    }

    [Fact]
    public void Separator_FindsRepeatedSeparator()
    {
        List<Match> matches = new SeparatorMatcher().Match("a-b-c-d");
        Assert.All(matches, m => Assert.Equal("-", m.Token));
        Assert.True(matches.Count >= 3);
    }

    [Fact]
    public void WordSequence_FindsConsecutiveWords()
    {
        List<Match> matches = new WordSequenceMatcher(Config).Match("onetwothree", null);
        WordSequenceMatch match = matches.OfType<WordSequenceMatch>().First();
        Assert.Equal(3, match.WordCount);
        Assert.Equal(new[] { "one", "two", "three" }, match.Words);
    }
}
