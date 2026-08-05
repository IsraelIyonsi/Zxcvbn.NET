using System.Collections.Generic;

namespace Zxcvbn.Internal;

// The default English feedback strings, ported verbatim from @zxcvbn-ts/language-en.
internal static class Translations
{
    internal static class Warnings
    {
        internal const string StraightRow = "Straight rows of keys on your keyboard are easy to guess.";
        internal const string KeyPattern = "Short keyboard patterns are easy to guess.";
        internal const string SimpleRepeat = "Repeated characters like \"aaa\" are easy to guess.";
        internal const string ExtendedRepeat = "Repeated character patterns like \"abcabcabc\" are easy to guess.";
        internal const string Sequences = "Common character sequences like \"abc\" are easy to guess.";
        internal const string RecentYears = "Recent years are easy to guess.";
        internal const string Dates = "Dates are easy to guess.";
        internal const string TopTen = "This is a heavily used password.";
        internal const string TopHundred = "This is a frequently used password.";
        internal const string Common = "This is a commonly used password.";
        internal const string SimilarToCommon = "This is similar to a commonly used password.";
        internal const string WordByItself = "Single words are easy to guess.";
        internal const string NamesByThemselves = "Single names or surnames are easy to guess.";
        internal const string CommonNames = "Common names and surnames are easy to guess.";
        internal const string UserInputs = "There should not be any personal or page related data.";
    }

    internal static class Suggestions
    {
        internal const string L33t = "Avoid predictable letter substitutions like '@' for 'a'.";
        internal const string ReverseWords = "Avoid reversed spellings of common words.";
        internal const string AllUppercase = "Capitalize some, but not all letters.";
        internal const string Capitalization = "Capitalize more than the first letter.";
        internal const string Dates = "Avoid dates and years that are associated with you.";
        internal const string RecentYears = "Avoid recent years.";
        internal const string AssociatedYears = "Avoid years that are associated with you.";
        internal const string Sequences = "Avoid common character sequences.";
        internal const string Repeated = "Avoid repeated words and characters.";
        internal const string LongerKeyboardPattern = "Use longer keyboard patterns and change typing direction multiple times.";
        internal const string AnotherWord = "Add more words that are less common.";
        internal const string UseWords = "Use multiple words, but avoid common phrases.";
        internal const string NoNeed = "You can create strong passwords without using symbols, numbers, or uppercase letters.";
    }

    // Time-estimation display templates, keyed exactly as zxcvbn-ts keys them. The {base}
    // placeholder is replaced with the rounded magnitude.
    internal static readonly IReadOnlyDictionary<string, string> TimeEstimation = new Dictionary<string, string>
    {
        ["ltSecond"] = "less than a second",
        ["second"] = "{base} second",
        ["seconds"] = "{base} seconds",
        ["minute"] = "{base} minute",
        ["minutes"] = "{base} minutes",
        ["hour"] = "{base} hour",
        ["hours"] = "{base} hours",
        ["day"] = "{base} day",
        ["days"] = "{base} days",
        ["month"] = "{base} month",
        ["months"] = "{base} months",
        ["year"] = "{base} year",
        ["years"] = "{base} years",
        ["centuries"] = "centuries",
    };
}
