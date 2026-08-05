using System.Collections.Generic;
using System.Linq;
using Zxcvbn.Internal.Matching;

namespace Zxcvbn.Tests;

public sealed class DateMatcherTests
{
    private static readonly DateMatcher Matcher = new();

    private static DateMatch? FullMatch(string password) =>
        Matcher.Match(password).OfType<DateMatch>().FirstOrDefault(m => m.I == 0 && m.J == password.Length - 1);

    [Theory]
    [InlineData("1/1/1991", 1991, 1, 1)]
    [InlineData("12/12/2012", 2012, 12, 12)]
    [InlineData("01-01-1970", 1970, 1, 1)]
    [InlineData("11.11.1991", 1991, 11, 11)]
    [InlineData("3_13_1997", 1997, 3, 13)]
    [InlineData("13/8/2019", 2019, 8, 13)]
    [InlineData("2019/8/13", 2019, 8, 13)]
    [InlineData("1991-11-11", 1991, 11, 11)]
    public void MatchesSeparatedDates(string password, int year, int month, int day)
    {
        DateMatch? match = FullMatch(password);
        Assert.NotNull(match);
        Assert.Equal(year, match!.Year);
        Assert.Equal(month, match.Month);
        Assert.Equal(day, match.Day);
    }

    [Theory]
    [InlineData("111991", 1991, 1, 1)]
    [InlineData("19991231", 1999, 12, 31)]
    [InlineData("12111990", 1990, 11, 12)]
    [InlineData("311299", 1999, 12, 31)]
    [InlineData("010203", 2003, 2, 1)]
    public void MatchesUnseparatedDates(string password, int year, int month, int day)
    {
        DateMatch? match = FullMatch(password);
        Assert.NotNull(match);
        Assert.Equal(year, match!.Year);
        Assert.Equal(month, match.Month);
        Assert.Equal(day, match.Day);
    }

    [Theory]
    [InlineData("45/67/8901")] // impossible day and month
    [InlineData("13/13/2013")] // month over 12 both ways
    [InlineData("00/00/0000")] // all zero
    [InlineData("32/13/99")]   // day and month out of range
    public void RejectsImpossibleDates(string password)
    {
        Assert.Null(FullMatch(password));
    }

    [Fact]
    public void SeparatorMustBeConsistent()
    {
        // mixed separators are not a valid separated date
        Assert.Null(FullMatch("13/8-2019"));
    }

    [Fact]
    public void FilterNoiseRemovesSubmatches()
    {
        // A single clean date must not also surface its own substrings as separate dates.
        List<Match> matches = Matcher.Match("13/08/2019");
        Assert.Single(matches);
        Assert.Equal("13/08/2019", matches[0].Token);
    }

    [Fact]
    public void TwoDigitYearExpansion()
    {
        // 87 -> 1987, 15 -> 2015 per zxcvbn's twoToFourDigitYear.
        DateMatch? older = FullMatch("1/1/87");
        DateMatch? newer = FullMatch("1/1/15");
        Assert.Equal(1987, older!.Year);
        Assert.Equal(2015, newer!.Year);
    }
}
