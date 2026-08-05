using System.Collections.Generic;
using System.Text.RegularExpressions;
using Zxcvbn.Internal.Scoring;

namespace Zxcvbn.Internal.Matching;

internal sealed class RepeatMatcher
{
    private static readonly Regex Greedy = new("(.+)\\1+", RegexOptions.Compiled);
    private static readonly Regex Lazy = new("(.+?)\\1+", RegexOptions.Compiled);
    private static readonly Regex LazyAnchored = new("^(.+?)\\1+$", RegexOptions.Compiled);

    private readonly ZxcvbnConfig _config;

    internal RepeatMatcher(ZxcvbnConfig config) => _config = config;

    internal List<Match> Match(string password, OmniMatcher omni)
    {
        var matches = new List<Match>();
        int lastIndex = 0;
        while (lastIndex < password.Length)
        {
            System.Text.RegularExpressions.Match greedyMatch = Greedy.Match(password, lastIndex);
            System.Text.RegularExpressions.Match lazyMatch = Lazy.Match(password, lastIndex);
            if (!greedyMatch.Success)
            {
                break;
            }

            (System.Text.RegularExpressions.Match match, string baseToken) = SelectMatch(greedyMatch, lazyMatch);
            if (!match.Success)
            {
                break;
            }

            int j = match.Index + match.Value.Length - 1;
            double baseGuesses = GetBaseGuesses(baseToken, omni);
            matches.Add(new RepeatMatch
            {
                I = match.Index,
                J = j,
                Token = match.Value,
                BaseToken = baseToken,
                BaseGuesses = baseGuesses,
                RepeatCount = match.Value.Length / baseToken.Length,
            });
            lastIndex = j + 1;
        }

        return matches;
    }

    private static (System.Text.RegularExpressions.Match Match, string BaseToken) SelectMatch(
        System.Text.RegularExpressions.Match greedyMatch,
        System.Text.RegularExpressions.Match lazyMatch)
    {
        if (lazyMatch.Success && greedyMatch.Value.Length > lazyMatch.Value.Length)
        {
            // greedy beats lazy for 'aabaab'. greedy's repeated string might itself be
            // repeated, so run an anchored lazy match on it to find the shortest unit.
            string baseToken = string.Empty;
            System.Text.RegularExpressions.Match temp = LazyAnchored.Match(greedyMatch.Value);
            if (temp.Success)
            {
                baseToken = temp.Groups[1].Value;
            }

            return (greedyMatch, baseToken);
        }

        // lazy beats greedy for 'aaaaa'.
        return (lazyMatch, lazyMatch.Success ? lazyMatch.Groups[1].Value : string.Empty);
    }

    private double GetBaseGuesses(string baseToken, OmniMatcher omni)
    {
        List<Match> matches = omni.Match(baseToken);
        MostGuessableResult analysis = MostGuessable.Analyze(_config, baseToken, matches);
        return analysis.Guesses;
    }
}
