using System.Collections.Generic;

namespace Zxcvbn.Internal;

internal static class FeedbackGenerator
{
    internal static Feedback GetFeedback(int score, IReadOnlyList<Match> sequence, ZxcvbnTranslations t)
    {
        if (sequence.Count == 0)
        {
            return new Feedback
            {
                Warning = null,
                Suggestions = new[] { t.Suggestions.UseWords, t.Suggestions.NoNeed },
            };
        }

        if (score > 2)
        {
            return new Feedback { Warning = null, Suggestions = System.Array.Empty<string>() };
        }

        string extraFeedback = t.Suggestions.AnotherWord;
        Match longestMatch = GetLongestMatch(sequence);
        (string? Warning, List<string> Suggestions)? matchFeedback = GetMatchFeedback(longestMatch, sequence.Count == 1, t);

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
    private static (string? Warning, List<string> Suggestions)? GetMatchFeedback(Match match, bool isSoleMatch, ZxcvbnTranslations t)
    {
        switch (match)
        {
            case BruteforceMatch:
            case SeparatorMatch:
                return null;
            case DateMatch:
                return (t.Warnings.Dates, new List<string> { t.Suggestions.Dates });
            case RegexMatch regex:
                return regex.RegexName == "recentYear"
                    ? (t.Warnings.RecentYears,
                        new List<string> { t.Suggestions.RecentYears, t.Suggestions.AssociatedYears })
                    : ((string?)null, new List<string>());
            case RepeatMatch repeat:
                return (
                    repeat.BaseToken.Length == 1 ? t.Warnings.SimpleRepeat : t.Warnings.ExtendedRepeat,
                    new List<string> { t.Suggestions.Repeated });
            case SequenceMatch:
                return (t.Warnings.Sequences, new List<string> { t.Suggestions.Sequences });
            case SpatialMatch spatial:
                return (
                    spatial.Turns == 1 ? t.Warnings.StraightRow : t.Warnings.KeyPattern,
                    new List<string> { t.Suggestions.LongerKeyboardPattern });
            case WordSequenceMatch wordSequence:
                return WordSequenceFeedback(wordSequence, t);
            case DictionaryMatch dictionary:
                return DictionaryFeedback(dictionary, isSoleMatch, t);
            default:
                return (null, new List<string>());
        }
    }

    private static (string? Warning, List<string> Suggestions) WordSequenceFeedback(WordSequenceMatch match, ZxcvbnTranslations t)
    {
        string? warning = match.WordCount >= 3 ? t.Warnings.Sequences : null;
        var suggestions = new List<string>
        {
            match.Ascending ? t.Suggestions.Sequences : t.Suggestions.AnotherWord,
        };
        if (match.WordCount > 2)
        {
            suggestions.Add(t.Suggestions.UseWords);
        }

        return (warning, suggestions);
    }

    private static (string? Warning, List<string> Suggestions) DictionaryFeedback(DictionaryMatch match, bool isSoleMatch, ZxcvbnTranslations t)
    {
        string? warning = GetDictionaryWarning(match, isSoleMatch, t);
        var suggestions = new List<string>();
        string word = match.Token;
        if (Constants.StartUpper.IsMatch(word))
        {
            suggestions.Add(t.Suggestions.Capitalization);
        }
        else if (Constants.AllUpperInverted.IsMatch(word) && word.ToLowerInvariant() != word)
        {
            suggestions.Add(t.Suggestions.AllUppercase);
        }

        if (match.Reversed && match.Token.Length >= 4)
        {
            suggestions.Add(t.Suggestions.ReverseWords);
        }

        if (match.L33t)
        {
            suggestions.Add(t.Suggestions.L33t);
        }

        return (warning, suggestions);
    }

    private static string? GetDictionaryWarning(DictionaryMatch match, bool isSoleMatch, ZxcvbnTranslations t)
    {
        string dictName = match.DictionaryName;

        // Mirrors @zxcvbn-ts dictionary feedback exactly. Upstream keys the shared password list
        // "passwords" and treats only the bare English "lastnames" as a surname list, while any
        // "firstnames*" list counts; the localized "lastnames-<lang>" lists deliberately do not.
        // Our resource names carry a scope/language suffix, so the equivalents are
        // "passwords-common" and "lastnames-en".
        bool isAName = dictName == "lastnames-en" || dictName.ToLowerInvariant().Contains("firstnames");

        if (dictName == "passwords-common")
        {
            if (isSoleMatch && !match.L33t && !match.Reversed)
            {
                if (match.Rank <= 10)
                {
                    return t.Warnings.TopTen;
                }

                if (match.Rank <= 100)
                {
                    return t.Warnings.TopHundred;
                }

                return t.Warnings.Common;
            }

            if (match.GuessesLog10 <= 4)
            {
                return t.Warnings.SimilarToCommon;
            }

            return null;
        }

        if (dictName.Contains("wikipedia"))
        {
            return isSoleMatch ? t.Warnings.WordByItself : null;
        }

        if (isAName)
        {
            return isSoleMatch ? t.Warnings.NamesByThemselves : t.Warnings.CommonNames;
        }

        if (dictName == "userInputs")
        {
            return t.Warnings.UserInputs;
        }

        return null;
    }
}
