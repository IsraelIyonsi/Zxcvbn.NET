using System;
using System.Collections.Generic;
using Zxcvbn.Internal.Data;

namespace Zxcvbn.Internal.Matching;

internal class DictionaryMatcher
{
    private readonly ZxcvbnConfig _config;
    private readonly bool _wordSequenceCheck;

    internal DictionaryMatcher(ZxcvbnConfig config, bool wordSequenceCheck = false)
    {
        _config = config;
        _wordSequenceCheck = wordSequenceCheck;
    }

    protected ZxcvbnConfig Config => _config;

    private IEnumerable<(IReadOnlyDictionary<string, int> Ranks, int MaxWordSize, string Name)> GetRankedDictionaries(
        UserInputsOptions? userInputs)
    {
        foreach (RankedDictionary dict in _config.Dictionaries)
        {
            if (_wordSequenceCheck && !_config.IsWordSequence(dict.Name))
            {
                continue;
            }

            yield return (dict.Ranks, dict.MaxWordSize, dict.Name);
        }

        if (!_wordSequenceCheck && userInputs is not null)
        {
            yield return (userInputs.RankedDictionary, userInputs.MaxWordSize, "userInputs");
        }
    }

    internal virtual List<DictionaryMatch> Match(string password, UserInputsOptions? userInputs, bool useLevenshtein = true)
    {
        var matches = new List<DictionaryMatch>();
        int passwordLength = password.Length;
        string passwordLower = password.ToLowerInvariant();

        foreach ((IReadOnlyDictionary<string, int> ranks, int maxWordSize, string name) in GetRankedDictionaries(userInputs))
        {
            int searchWidth = Math.Min(maxWordSize, passwordLength);
            for (int i = 0; i < passwordLength; i += 1)
            {
                int searchEnd = Math.Min(i + searchWidth, passwordLength);
                for (int j = i; j < searchEnd; j += 1)
                {
                    string usedPassword = passwordLower.Substring(i, j - i + 1);
                    bool isInDictionary = ranks.ContainsKey(usedPassword);

                    int? levDistance = null;
                    string? levEntry = null;
                    bool isFullPassword = i == 0 && j == passwordLength - 1;
                    if (_config.UseLevenshteinDistance && isFullPassword && !isInDictionary && useLevenshtein)
                    {
                        (levDistance, levEntry) = Levenshtein.Find(usedPassword, ranks, _config.LevenshteinThreshold);
                    }

                    bool isLevenshteinMatch = levEntry is not null;
                    if (!isInDictionary && !isLevenshteinMatch)
                    {
                        continue;
                    }

                    string usedRankPassword = isLevenshteinMatch ? levEntry! : usedPassword;
                    matches.Add(new DictionaryMatch
                    {
                        I = i,
                        J = j,
                        Token = password.Substring(i, j - i + 1),
                        MatchedWord = usedPassword,
                        Rank = ranks[usedRankPassword],
                        DictionaryName = name,
                        Reversed = false,
                        L33t = false,
                        LevenshteinDistance = levDistance,
                        LevenshteinDistanceEntry = levEntry,
                    });
                }
            }
        }

        return matches;
    }
}
