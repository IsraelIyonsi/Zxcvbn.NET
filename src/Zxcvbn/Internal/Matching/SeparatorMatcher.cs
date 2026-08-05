using System.Collections.Generic;
using System.Text.RegularExpressions;

namespace Zxcvbn.Internal.Matching;

internal sealed class SeparatorMatcher
{
    // The characters treated as separators when detecting the most-used separator. Note the
    // backslash from SEPARATOR_CHARS is intentionally excluded: zxcvbn-ts builds its detection
    // character class as `[ ,;:|/\_.-]`, where the backslash is consumed as an escape and so
    // never actually matches. This port reproduces that behaviour exactly.
    private static readonly HashSet<char> DetectChars = new()
    {
        ' ', ',', ';', ':', '|', '/', '_', '.', '-',
    };

    internal List<Match> Match(string password)
    {
        var result = new List<Match>();
        if (password.Length == 0)
        {
            return result;
        }

        char? mostUsed = GetMostUsedSeparatorChar(password);
        if (mostUsed is not { } separator)
        {
            return result;
        }

        Regex isSeparator = GetSeparatorRegex(separator);
        foreach (System.Text.RegularExpressions.Match match in isSeparator.Matches(password))
        {
            // add one to the index because the regex captures the character before the
            // separator (a portable substitute for a negative lookbehind).
            int i = match.Index + 1;
            result.Add(new SeparatorMatch
            {
                I = i,
                J = i,
                Token = separator.ToString(),
            });
        }

        return result;
    }

    private static char? GetMostUsedSeparatorChar(string password)
    {
        // preserve first-occurrence order so ties resolve exactly as zxcvbn-ts's Map does.
        var order = new List<char>();
        var counts = new Dictionary<char, int>();
        foreach (char c in password)
        {
            if (!DetectChars.Contains(c))
            {
                continue;
            }

            if (counts.TryGetValue(c, out int existing))
            {
                counts[c] = existing + 1;
            }
            else
            {
                counts[c] = 1;
                order.Add(c);
            }
        }

        if (order.Count == 0)
        {
            return null;
        }

        char best = order[0];
        int bestCount = counts[best];
        foreach (char c in order)
        {
            if (counts[c] > bestCount)
            {
                best = c;
                bestCount = counts[c];
            }
        }

        if (bestCount < 2)
        {
            return null;
        }

        return best;
    }

    private static Regex GetSeparatorRegex(char separator)
    {
        string s = separator.ToString();
        // Mirror zxcvbn-ts exactly: the separator is inserted raw (unescaped) into the
        // pattern. For the possible separator characters this yields identical semantics in
        // .NET as in JavaScript, including the special handling of '.' and '|'.
        return new Regex($"([^{s}\n])({s})(?!{s})");
    }
}
