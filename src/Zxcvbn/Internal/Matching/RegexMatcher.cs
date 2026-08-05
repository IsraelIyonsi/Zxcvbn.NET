using System.Collections.Generic;
using System.Text.RegularExpressions;

namespace Zxcvbn.Internal.Matching;

internal sealed class RegexMatcher
{
    internal List<Match> Match(string password)
    {
        var matches = new List<Match>();
        foreach (System.Text.RegularExpressions.Match m in Constants.RecentYear.Matches(password))
        {
            matches.Add(new RegexMatch
            {
                I = m.Index,
                J = m.Index + m.Value.Length - 1,
                Token = m.Value,
                RegexName = "recentYear",
            });
        }

        return MatchOrdering.Sorted(matches);
    }
}
