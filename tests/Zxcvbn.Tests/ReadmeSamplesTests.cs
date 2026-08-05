using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Identity;
using Zxcvbn;

namespace Zxcvbn.Tests;

// Every code sample from the README is reproduced here so that it is guaranteed to compile
// and behave as documented.
public sealed class ReadmeSamplesTests
{
    [Fact]
    public void OneLiner()
    {
        Result result = Core.EvaluatePassword("Tr0ub4dour&3");
        Assert.InRange(result.Score, 0, 4);
        Assert.True(result.GuessesLog10 > 0);
        Assert.False(string.IsNullOrEmpty(result.CrackTimesDisplay.OfflineSlowHashing1e4PerSecond));
    }

    [Fact]
    public void ReusableAnalyzerWithCustomDictionary()
    {
        var options = new ZxcvbnOptions();
        options.AddDictionary("company", new[] { "acmecorp", "acme", "roadrunner" });

        var analyzer = new ZxcvbnAnalyzer(options);
        Result result = analyzer.Evaluate("acmecorp2024");

        Assert.Contains(result.Sequence, m => m is DictionaryMatch d && d.DictionaryName == "company");
    }

    [Fact]
    public void UserInputsSample()
    {
        var analyzer = new ZxcvbnAnalyzer();

        string[] known = { "jane.doe@example.com", "jane", "doe", "acme" };
        Result withKnown = analyzer.Evaluate("janedoe@acme", known);
        Result withoutKnown = analyzer.Evaluate("janedoe@acme");

        Assert.True(withKnown.Guesses <= withoutKnown.Guesses);
    }

    [Fact]
    public void InspectingTheDetails()
    {
        Result result = Core.EvaluatePassword("qwerty12/12/2012");
        var descriptions = new List<string>();
        foreach (Match match in result.Sequence)
        {
            string extra = match switch
            {
                DictionaryMatch d => $"word '{d.MatchedWord}' from {d.DictionaryName}",
                SpatialMatch s => $"keyboard walk on {s.Graph}",
                DateMatch date => $"date {date.Year}-{date.Month}-{date.Day}",
                _ => match.Pattern,
            };
            descriptions.Add($"{match.Token}: {extra}");
        }

        Assert.NotEmpty(descriptions);
    }

    private sealed class TestUser
    {
        public string UserName { get; set; } = "tester";
    }

    [Fact]
    public void IdentityValidatorSampleCompilesAndConstructs()
    {
        var validator = new ZxcvbnPasswordValidator<TestUser>(minimumScore: 3);
        Assert.NotNull(validator);
    }
}

// Reproduced verbatim from the README's ASP.NET Core Identity section.
public sealed class ZxcvbnPasswordValidator<TUser> : IPasswordValidator<TUser>
    where TUser : class
{
    private readonly ZxcvbnAnalyzer _analyzer = new();
    private readonly int _minimumScore;

    public ZxcvbnPasswordValidator(int minimumScore = 3) => _minimumScore = minimumScore;

    public Task<IdentityResult> ValidateAsync(UserManager<TUser> manager, TUser user, string? password)
    {
        if (password is null)
        {
            return Task.FromResult(IdentityResult.Failed(new IdentityError
            {
                Code = "PasswordRequired",
                Description = "A password is required.",
            }));
        }

        var userInputs = new List<string>();
        string? userName = manager.GetUserNameAsync(user).GetAwaiter().GetResult();
        if (!string.IsNullOrEmpty(userName))
        {
            userInputs.Add(userName);
        }

        Result result = _analyzer.Evaluate(password, userInputs);
        if (result.Score >= _minimumScore)
        {
            return Task.FromResult(IdentityResult.Success);
        }

        string message = result.Feedback.Warning ?? "This password is too easy to guess.";
        if (result.Feedback.Suggestions.Count > 0)
        {
            message += " " + string.Join(" ", result.Feedback.Suggestions);
        }

        return Task.FromResult(IdentityResult.Failed(new IdentityError
        {
            Code = "PasswordTooWeak",
            Description = message,
        }));
    }
}
