using System.Collections.Generic;

namespace Zxcvbn.Internal.Matching;

internal sealed class ReverseMatcher
{
    private readonly DictionaryMatcher _inner;

    internal ReverseMatcher(ZxcvbnConfig config, bool wordSequenceCheck = false)
    {
        _inner = new DictionaryMatcher(config, wordSequenceCheck);
    }

    internal List<DictionaryMatch> Match(string password, UserInputsOptions? userInputs)
    {
        int length = password.Length;
        char[] reversedChars = password.ToCharArray();
        System.Array.Reverse(reversedChars);
        string reversed = new(reversedChars);

        var result = new List<DictionaryMatch>();
        foreach (DictionaryMatch match in _inner.Match(reversed, userInputs))
        {
            char[] tokenChars = match.Token.ToCharArray();
            System.Array.Reverse(tokenChars);
            result.Add(new DictionaryMatch
            {
                I = length - 1 - match.J,
                J = length - 1 - match.I,
                Token = new string(tokenChars),
                MatchedWord = match.MatchedWord,
                Rank = match.Rank,
                DictionaryName = match.DictionaryName,
                Reversed = true,
                L33t = false,
                LevenshteinDistance = match.LevenshteinDistance,
                LevenshteinDistanceEntry = match.LevenshteinDistanceEntry,
            });
        }

        return result;
    }
}
