using System.Linq;

namespace Zxcvbn.Tests;

public sealed class FeedbackTests
{
    private static readonly ZxcvbnAnalyzer Analyzer = new();

    [Fact]
    public void TopTenPassword_WarnsHeavilyUsed()
    {
        Feedback f = Analyzer.Evaluate("password").Feedback;
        Assert.Equal("This is a heavily used password.", f.Warning);
        Assert.Contains("Add more words that are less common.", f.Suggestions);
    }

    [Fact]
    public void StrongPassword_HasNoFeedback()
    {
        Feedback f = Analyzer.Evaluate("correcthorsebatterystaple").Feedback;
        Assert.Null(f.Warning);
        Assert.Empty(f.Suggestions);
    }

    [Fact]
    public void EmptyPassword_SuggestsUsingWords()
    {
        Feedback f = Analyzer.Evaluate(string.Empty).Feedback;
        Assert.Null(f.Warning);
        Assert.Equal(
            new[]
            {
                "Use multiple words, but avoid common phrases.",
                "You can create strong passwords without using symbols, numbers, or uppercase letters.",
            },
            f.Suggestions.ToArray());
    }

    [Fact]
    public void SimpleRepeat_WarnsRepeatedCharacters()
    {
        Feedback f = Analyzer.Evaluate("aaaaaa").Feedback;
        Assert.Equal("Repeated characters like \"aaa\" are easy to guess.", f.Warning);
        Assert.Contains("Avoid repeated words and characters.", f.Suggestions);
    }

    [Fact]
    public void L33tWord_SuggestsAvoidingSubstitutions()
    {
        Feedback f = Analyzer.Evaluate("p@ssw0rd").Feedback;
        Assert.Contains("Avoid predictable letter substitutions like '@' for 'a'.", f.Suggestions);
    }
}
