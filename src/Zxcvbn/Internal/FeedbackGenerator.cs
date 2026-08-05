using System.Collections.Generic;

namespace Zxcvbn.Internal;

internal static class FeedbackGenerator
{
    internal static Feedback GetFeedback(int score, IReadOnlyList<Match> sequence)
    {
        if (sequence.Count == 0)
        {
            return new Feedback
            {
                Warning = null,
                Suggestions = new[] { Translations.Suggestions.UseWords, Translations.Suggestions.NoNeed },
            };
        }

        if (score > 2)
        {
            return new Feedback { Warning = null, Suggestions = System.Array.Empty<string>() };
        }

        string extraFeedback = Translations.Suggestions.AnotherWord;
        Match longestMatch = GetLongestMatch(sequence);
        (string? Warning, List<string> Suggestions)? matchFeedback = GetMatchFeedback(longestMatch, sequence.Count == 1);

        if (matchFeedback is { } fb)
        {
            var suggestions = new List<string> { extraFeedback };
            suggestions.AddRange(fb.Suggestions);
            return new Feedback { Warning = fb.Warning, Suggestions = suggestions };
        }

        return new Feedback { Warning = null, Suggestions = new[] { extraFeedback } };
    }

    private static Match GetLongestMatch(IReadOnlyList<Match> sequence)
    {
        Match longest = sequence[0];
        for (int i = 1; i < sequence.Count; i += 1)
        {
            if (sequence[i].Token.Length > longest.Token.Length)
            {
                longest = sequence[i];
            }
        }

        return longest;
    }

    // Returns null when the match type has no feedback (bruteforce, separator). Returns an
    // empty warning/suggestions pair for unknown types.
    private static (string? Warning, List<string> Suggestions)? GetMatchFeedback(Match match, bool isSoleMatch)
    {
        switch (match)
        {
            case BruteforceMatch:
            case SeparatorMatch:
                return null;
            case DateMatch:
                return (Translations.Warnings.Dates, new List<string> { Translations.Suggestions.Dates });
            case RegexMatch regex:
                return regex.RegexName == "recentYear"
                    ? (Translations.Warnings.RecentYears,
                        new List<string> { Translations.Suggestions.RecentYears, Translations.Suggestions.AssociatedYears })
                    : ((string?)null, new List<string>());
            case RepeatMatch repeat:
                return (
                    repeat.BaseToken.Length == 1 ? Translations.Warnings.SimpleRepeat : Translations.Warnings.ExtendedRepeat,
                    new List<string> { Translations.Suggestions.Repeated });
            case SequenceMatch:
                return (Translations.Warnings.Sequences, new List<string> { Translations.Suggestions.Sequences });
            case SpatialMatch spatial:
                return (
                    spatial.Turns == 1 ? Translations.Warnings.StraightRow : Translations.Warnings.KeyPattern,
                    new List<string> { Translations.Suggestions.LongerKeyboardPattern });
            case WordSequenceMatch wordSequence:
                return WordSequenceFeedback(wordSequence);
            case DictionaryMatch dictionary:
                return DictionaryFeedback(dictionary, isSoleMatch);
            default:
                return (null, new List<string>());
        }
    }

    private static (string? Warning, List<string> Suggestions) WordSequenceFeedback(WordSequenceMatch match)
    {
        string? warning = match.WordCount >= 3 ? Translations.Warnings.Sequences : null;
        var suggestions = new List<string>
        {
            match.Ascending ? Translations.Suggestions.Sequences : Translations.Suggestions.AnotherWord,
        };
        if (match.WordCount > 2)
        {
            suggestions.Add(Translations.Suggestions.UseWords);
        }

        return (warning, suggestions);
    }

    private static (string? Warning, List<string> Suggestions) DictionaryFeedback(DictionaryMatch match, bool isSoleMatch)
    {
        string? warning = GetDictionaryWarning(match, isSoleMatch);
        var suggestions = new List<string>();
        string word = match.Token;
        if (Constants.StartUpper.IsMatch(word))
        {
            suggestions.Add(Translations.Suggestions.Capitalization);
        }
        else if (Constants.AllUpperInverted.IsMatch(word) && word.ToLowerInvariant() != word)
        {
            suggestions.Add(Translations.Suggestions.AllUppercase);
        }

        if (match.Reversed && match.Token.Length >= 4)
        {
            suggestions.Add(Translations.Suggestions.ReverseWords);
        }

        if (match.L33t)
        {
            suggestions.Add(Translations.Suggestions.L33t);
        }

        return (warning, suggestions);
    }

    private static string? GetDictionaryWarning(DictionaryMatch match, bool isSoleMatch)
    {
        string dictName = match.DictionaryName;
        string lower = dictName.ToLowerInvariant();
        bool isAName = lower.Contains("lastnames") || lower.Contains("firstnames") || lower.Contains("names");

        if (dictName.Contains("passwords"))
        {
            if (isSoleMatch && !match.L33t && !match.Reversed)
            {
                if (match.Rank <= 10)
                {
                    return Translations.Warnings.TopTen;
                }

                if (match.Rank <= 100)
                {
                    return Translations.Warnings.TopHundred;
                }

                return Translations.Warnings.Common;
            }

            if (match.GuessesLog10 <= 4)
            {
                return Translations.Warnings.SimilarToCommon;
            }

            return null;
        }

        if (dictName.Contains("wikipedia"))
        {
            return isSoleMatch ? Translations.Warnings.WordByItself : null;
        }

        if (isAName)
        {
            return isSoleMatch ? Translations.Warnings.NamesByThemselves : Translations.Warnings.CommonNames;
        }

        if (dictName.Contains("userInputs"))
        {
            return Translations.Warnings.UserInputs;
        }

        return null;
    }
}
