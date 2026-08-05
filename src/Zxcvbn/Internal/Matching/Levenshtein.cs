using System;
using System.Collections.Generic;
using System.Linq;

namespace Zxcvbn.Internal.Matching;

internal static class Levenshtein
{
    internal static (int? Distance, string? Entry) Find(
        string password,
        IReadOnlyDictionary<string, int> rankedDictionary,
        int threshold)
    {
        // Walk entries in ascending rank order so the winner is deterministic regardless of the
        // dictionary's iteration order (this affects only the opt-in Levenshtein path).
        foreach (string entry in rankedDictionary.OrderBy(kv => kv.Value).Select(kv => kv.Key))
        {
            int usedThreshold = GetUsedThreshold(password, entry, threshold);
            if (Math.Abs(password.Length - entry.Length) > usedThreshold)
            {
                continue;
            }

            int distance = Distance(password, entry);
            if (distance <= usedThreshold)
            {
                return (distance, entry);
            }
        }

        return (null, null);
    }

    private static int GetUsedThreshold(string password, string entry, int threshold)
    {
        bool isPasswordTooShort = password.Length <= entry.Length;
        bool isThresholdLongerThanPassword = password.Length <= threshold;
        bool shouldUsePasswordLength = isPasswordTooShort || isThresholdLongerThanPassword;
        return shouldUsePasswordLength ? (int)Math.Ceiling(password.Length / 4.0) : threshold;
    }

    private static int Distance(string a, string b)
    {
        if (a == b)
        {
            return 0;
        }

        if (a.Length == 0)
        {
            return b.Length;
        }

        if (b.Length == 0)
        {
            return a.Length;
        }

        var previous = new int[b.Length + 1];
        var current = new int[b.Length + 1];
        for (int j = 0; j <= b.Length; j += 1)
        {
            previous[j] = j;
        }

        for (int i = 0; i < a.Length; i += 1)
        {
            current[0] = i + 1;
            for (int j = 0; j < b.Length; j += 1)
            {
                int cost = a[i] == b[j] ? 0 : 1;
                current[j + 1] = Math.Min(Math.Min(current[j] + 1, previous[j + 1] + 1), previous[j] + cost);
            }

            (previous, current) = (current, previous);
        }

        return previous[b.Length];
    }
}
