using System;
using System.Linq;

namespace Zxcvbn.Tests;

public sealed class BehaviorTests
{
    private static readonly ZxcvbnAnalyzer Analyzer = new();

    [Fact]
    public void NullPassword_Throws()
    {
        Assert.Throws<ArgumentNullException>(() => Analyzer.Evaluate(null!));
        Assert.Throws<ArgumentNullException>(() => Core.EvaluatePassword(null!));
    }

    [Fact]
    public void EmptyPassword_ReturnsValidZeroResult()
    {
        Result result = Analyzer.Evaluate(string.Empty);
        Assert.Equal(0, result.Score);
        Assert.Equal(1, result.Guesses);
        Assert.Equal(0, result.GuessesLog10);
        Assert.Empty(result.Sequence);
        Assert.Null(result.Feedback.Warning);
        Assert.True(result.CalcTimeMs >= 0);
    }

    [Fact]
    public void LongPassword_IsCappedNotThrown()
    {
        string longPassword = new('a', 5000);
        Result result = Analyzer.Evaluate(longPassword);
        Assert.Equal(256, result.Password.Length);
    }

    [Fact]
    public void VeryLongPassword_PreCap_DoesNotThrow()
    {
        string huge = string.Concat(Enumerable.Repeat("aA1!qwerty", 1000)); // 10,000 chars
        Result result = Analyzer.Evaluate(huge);
        Assert.Equal(256, result.Password.Length);
    }

    [Fact]
    public void UserInputs_TankTheScore()
    {
        const string password = "supersecretcompanyname";
        Result without = Analyzer.Evaluate(password);
        Result with = Analyzer.Evaluate(password, new[] { "supersecretcompanyname" });
        Assert.True(with.Guesses < without.Guesses);
        Assert.True(with.Score <= without.Score);
        Assert.Contains(with.Sequence, m => m is DictionaryMatch d && d.DictionaryName == "userInputs");
    }

    [Fact]
    public void Evaluation_IsDeterministic()
    {
        Result a = Analyzer.Evaluate("Tr0ub4dour&3");
        Result b = Analyzer.Evaluate("Tr0ub4dour&3");
        Assert.Equal(a.Guesses, b.Guesses);
        Assert.Equal(a.Score, b.Score);
        Assert.Equal(
            a.Sequence.Select(m => (m.Pattern, m.I, m.J)),
            b.Sequence.Select(m => (m.Pattern, m.I, m.J)));
    }

    [Fact]
    public void Score_UsesStandardThresholds()
    {
        Assert.Equal(0, Analyzer.Evaluate("password").Score);
        Assert.Equal(4, Analyzer.Evaluate("correcthorsebatterystaple").Score);
    }

    [Fact]
    public void CrackTimes_ArePopulatedAndOrdered()
    {
        Result r = Analyzer.Evaluate("Tr0ub4dour&3");
        CrackTimesSeconds s = r.CrackTimesSeconds;
        // slower attackers take at least as long as faster ones
        Assert.True(s.OnlineThrottling100PerHour >= s.OnlineNoThrottling10PerSecond);
        Assert.True(s.OnlineNoThrottling10PerSecond >= s.OfflineSlowHashing1e4PerSecond);
        Assert.True(s.OfflineSlowHashing1e4PerSecond >= s.OfflineFastHashing1e10PerSecond);
        Assert.False(string.IsNullOrEmpty(r.CrackTimesDisplay.OfflineFastHashing1e10PerSecond));
    }
}
