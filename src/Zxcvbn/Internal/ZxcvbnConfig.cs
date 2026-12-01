using System;
using System.Collections.Generic;
using Zxcvbn.Internal.Data;
using Zxcvbn.Internal.Matching.Unmunger;

namespace Zxcvbn.Internal;

// The immutable, resolved configuration an analyzer runs against. Built once from a
// ZxcvbnOptions instance and safe to share across threads.
internal sealed class ZxcvbnConfig
{
    internal required IReadOnlyList<RankedDictionary> Dictionaries { get; init; }

    internal required ZxcvbnTranslations Translations { get; init; }

    internal required TrieNode TrieRoot { get; init; }

    internal required IReadOnlyDictionary<string, IReadOnlyDictionary<string, string?[]>> Graphs { get; init; }

    internal bool UseLevenshteinDistance { get; init; }

    internal int LevenshteinThreshold { get; init; } = 2;

    internal int L33tMaxSubstitutions { get; init; } = 100;

    internal int MaxLength { get; init; } = 256;

    internal bool IsWordSequence(string key)
    {
        foreach (string name in Constants.WordSequenceNames)
        {
            if (key == name || key.StartsWith($"{name}-", StringComparison.Ordinal))
            {
                return true;
            }
        }

        return false;
    }
}
