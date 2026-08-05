using System.Collections.Generic;
using System.Linq;

namespace Zxcvbn.Internal.Matching;

internal sealed class WordSequenceMatcher
{
    private readonly DictionaryMatcher _dictionary;
    private readonly L33tMatcher _dictionaryL33t;
    private readonly ReverseMatcher _dictionaryReverse;

    internal WordSequenceMatcher(ZxcvbnConfig config)
    {
        _dictionary = new DictionaryMatcher(config, wordSequenceCheck: true);
        _dictionaryL33t = new L33tMatcher(config, wordSequenceCheck: true);
        _dictionaryReverse = new ReverseMatcher(config, wordSequenceCheck: true);
    }

    private sealed class WordMatch
    {
        internal string Word { get; init; } = string.Empty;
        internal int I { get; init; }
        internal int J { get; init; }
        internal int Rank { get; init; }
        internal string DictionaryName { get; init; } = string.Empty;
    }

    internal List<Match> Match(string password, UserInputsOptions? userInputs)
    {
        List<DictionaryMatch> all = new();
        all.AddRange(_dictionary.Match(password, userInputs));
        all.AddRange(_dictionaryL33t.Match(password, userInputs));
        all.AddRange(_dictionaryReverse.Match(password, userInputs));

        List<DictionaryMatch> filtered = FilterDictionaryMatches(all);
        List<WordMatch> wordMatches = filtered
            .Select(m => new WordMatch { Word = m.MatchedWord, I = m.I, J = m.J, Rank = m.Rank, DictionaryName = m.DictionaryName })
            .ToList();

        return FindWordSequences(wordMatches, password);
    }

    private static List<DictionaryMatch> FilterDictionaryMatches(List<DictionaryMatch> matches)
    {
        List<DictionaryMatch> sorted = matches
            .OrderBy(m => m.I)
            .ThenBy(m => m.J)
            .ThenBy(m => m.Reversed ? 1 : 0)
            .ThenBy(m => m.L33t ? 1 : 0)
            .ThenBy(m => m.Rank)
            .ToList();

        var acc = new List<DictionaryMatch>();
        foreach (DictionaryMatch match in sorted)
        {
            DictionaryMatch? last = acc.Count > 0 ? acc[^1] : null;
            if (last is null || match.I > last.J)
            {
                acc.Add(match);
            }
        }

        return acc;
    }

    private List<Match> FindWordSequences(List<WordMatch> wordMatches, string password)
    {
        var sequences = new List<Match>();
        if (wordMatches.Count == 0)
        {
            return sequences;
        }

        List<WordMatch> sortedMatches = wordMatches.OrderBy(m => m.I).ToList();
        for (int startIdx = 0; startIdx < sortedMatches.Count; startIdx += 1)
        {
            sequences.AddRange(FindSequencesFromStart(sortedMatches, startIdx, password));
        }

        return sequences;
    }

    private List<Match> FindSequencesFromStart(List<WordMatch> sortedMatches, int startIdx, string password)
    {
        var sequences = new List<Match>();
        WordMatch startMatch = sortedMatches[startIdx];
        var currentSequence = new List<WordMatch> { startMatch };
        int currentEnd = startMatch.J;

        for (int nextIdx = startIdx + 1; nextIdx < sortedMatches.Count; nextIdx += 1)
        {
            WordMatch nextMatch = sortedMatches[nextIdx];
            if (IsValidWordSequence(currentSequence, nextMatch, password))
            {
                currentSequence.Add(nextMatch);
                currentEnd = nextMatch.J;
            }
            else if (nextMatch.I > currentEnd)
            {
                if (currentSequence.Count > 1)
                {
                    sequences.Add(CreateWordSequenceMatch(currentSequence, password));
                }

                currentSequence = new List<WordMatch> { nextMatch };
                currentEnd = nextMatch.J;
            }
        }

        if (currentSequence.Count > 1)
        {
            sequences.Add(CreateWordSequenceMatch(currentSequence, password));
        }

        return sequences;
    }

    private static bool IsValidWordSequence(List<WordMatch> currentSequence, WordMatch nextMatch, string password)
    {
        WordMatch lastWord = currentSequence[^1];
        // filtered matches are non-overlapping, so nextMatch.I >= lastWord.J + 1 always holds
        // and this length is non-negative (matching JS slice, which would clamp to "").
        int start = lastWord.J + 1;
        string textBetween = nextMatch.I <= start ? string.Empty : password.Substring(start, nextMatch.I - start);
        bool isSimpleConcat = textBetween.Length == 0;
        bool hasValidSeparator = textBetween is "" or " " or "-" or "_" or ".";
        bool isCamelCase = textBetween.Length == 1
            && textBetween == textBetween.ToUpperInvariant()
            && textBetween != textBetween.ToLowerInvariant();
        return hasValidSeparator || isSimpleConcat || isCamelCase;
    }

    private static WordSequenceMatch CreateWordSequenceMatch(List<WordMatch> sequence, string password)
    {
        WordMatch firstMatch = sequence[0];
        WordMatch lastMatch = sequence[^1];
        List<string> words = sequence.Select(m => m.Word).ToList();

        bool ascending = true;
        for (int i = 1; i < sequence.Count; i += 1)
        {
            if (sequence[i].Rank < sequence[i - 1].Rank)
            {
                ascending = false;
                break;
            }
        }

        string dictionaryName = GetMostCommon(sequence.Select(m => m.DictionaryName).ToList()) ?? firstMatch.DictionaryName;

        return new WordSequenceMatch
        {
            I = firstMatch.I,
            J = lastMatch.J,
            Token = password.Substring(firstMatch.I, lastMatch.J - firstMatch.I + 1),
            Words = words,
            WordCount = words.Count,
            DictionaryName = dictionaryName,
            Ascending = ascending,
        };
    }

    private static string? GetMostCommon(List<string> items)
    {
        if (items.Count == 0)
        {
            return null;
        }

        var counts = new Dictionary<string, int>();
        int maxCount = 0;
        string? mostCommon = null;
        foreach (string item in items)
        {
            int count = (counts.TryGetValue(item, out int c) ? c : 0) + 1;
            counts[item] = count;
            if (count > maxCount)
            {
                maxCount = count;
                mostCommon = item;
            }
        }

        return mostCommon;
    }
}
