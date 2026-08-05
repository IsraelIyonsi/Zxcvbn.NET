using System.Collections.Generic;
using System.Linq;
using Zxcvbn.Internal.Matching.Unmunger;

namespace Zxcvbn.Internal.Matching;

internal sealed class L33tMatcher
{
    private readonly ZxcvbnConfig _config;
    private readonly DictionaryMatcher _inner;

    internal L33tMatcher(ZxcvbnConfig config, bool wordSequenceCheck = false)
    {
        _config = config;
        _inner = new DictionaryMatcher(config, wordSequenceCheck);
    }

    internal List<DictionaryMatch> Match(string password, UserInputsOptions? userInputs)
    {
        var matches = new List<DictionaryMatch>();
        IReadOnlyList<CleanPassword> subbedPasswords =
            CleanPasswords.Get(password, _config.L33tMaxSubstitutions, _config.TrieRoot);
        bool hasFullMatch = false;

        foreach (CleanPassword subbedPassword in subbedPasswords)
        {
            if (hasFullMatch)
            {
                break;
            }

            List<DictionaryMatch> matchedDictionary =
                _inner.Match(subbedPassword.Password, userInputs, useLevenshtein: subbedPassword.IsFullSubstitution);
            foreach (DictionaryMatch match in matchedDictionary)
            {
                Extras extras = GetExtras(subbedPassword, match.I, match.J);
                string token = password.Substring(extras.I, extras.J - extras.I + 1);

                if (!hasFullMatch)
                {
                    // Compare in original-password coordinates (extras), not subbed coordinates,
                    // so the full-match short-circuit also fires for length-changing subs.
                    hasFullMatch = extras.I == 0 && extras.J == password.Length - 1;
                }

                var newMatch = new DictionaryMatch
                {
                    I = extras.I,
                    J = extras.J,
                    Token = token,
                    MatchedWord = match.MatchedWord,
                    Rank = match.Rank,
                    DictionaryName = match.DictionaryName,
                    Reversed = match.Reversed,
                    L33t = true,
                    Subs = extras.Subs,
                    SubDisplay = extras.SubDisplay,
                    LevenshteinDistance = match.LevenshteinDistance,
                    LevenshteinDistanceEntry = match.LevenshteinDistanceEntry,
                };

                if (!string.Equals(token.ToLowerInvariant(), match.MatchedWord, System.StringComparison.Ordinal)
                    && !IsAlreadyIncluded(matches, newMatch))
                {
                    matches.Add(newMatch);
                }
            }
        }

        return matches.Where(m => m.Token.Length > 1).ToList();
    }

    private static bool IsAlreadyIncluded(List<DictionaryMatch> matches, DictionaryMatch newMatch)
    {
        // mirror zxcvbn-ts: every property except the substitution list must be equal.
        return matches.Any(m =>
            m.I == newMatch.I &&
            m.J == newMatch.J &&
            m.Token == newMatch.Token &&
            m.MatchedWord == newMatch.MatchedWord &&
            m.Rank == newMatch.Rank &&
            m.DictionaryName == newMatch.DictionaryName &&
            m.Reversed == newMatch.Reversed &&
            m.L33t == newMatch.L33t &&
            m.SubDisplay == newMatch.SubDisplay &&
            m.LevenshteinDistance == newMatch.LevenshteinDistance &&
            m.LevenshteinDistanceEntry == newMatch.LevenshteinDistanceEntry);
    }

    private sealed class Extras
    {
        internal int I { get; init; }
        internal int J { get; init; }
        internal IReadOnlyList<L33tSubstitution> Subs { get; init; } = System.Array.Empty<L33tSubstitution>();
        internal string SubDisplay { get; init; } = string.Empty;
    }

    private static Extras GetExtras(CleanPassword passwordWithSubs, int i, int j)
    {
        int iUnsubbed = i;
        foreach (L33tChange change in passwordWithSubs.Changes)
        {
            if (change.I < i)
            {
                iUnsubbed = iUnsubbed - change.Letter.Length + change.Substitution.Length;
            }
        }

        var usedChanges = passwordWithSubs.Changes.Where(c => c.I >= i && c.I <= j).ToList();
        int jUnsubbed = j - i + iUnsubbed;
        foreach (L33tChange change in usedChanges)
        {
            jUnsubbed = jUnsubbed - change.Letter.Length + change.Substitution.Length;
        }

        var filtered = new List<L33tSubstitution>();
        var subDisplay = new List<string>();
        foreach (L33tChange change in usedChanges)
        {
            bool exists = filtered.Any(t => t.Letter == change.Letter && t.Substitution == change.Substitution);
            if (!exists)
            {
                filtered.Add(new L33tSubstitution { Letter = change.Letter, Substitution = change.Substitution });
                subDisplay.Add($"{change.Substitution} -> {change.Letter}");
            }
        }

        return new Extras
        {
            I = iUnsubbed,
            J = jUnsubbed,
            Subs = filtered,
            SubDisplay = string.Join(", ", subDisplay),
        };
    }
}
