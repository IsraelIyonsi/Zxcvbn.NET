using System.Collections.Generic;
using System.Linq;

namespace Zxcvbn.Internal.Matching;

internal static class MatchOrdering
{
    // sort on i primary, j secondary. Uses a stable sort so that, for matches spanning the
    // same [i, j], the original (matcher) order is preserved exactly as in zxcvbn-ts, whose
    // Array.prototype.sort is stable.
    internal static int Compare(Match a, Match b)
    {
        int byI = a.I.CompareTo(b.I);
        return byI != 0 ? byI : a.J.CompareTo(b.J);
    }

    internal static List<Match> Sorted(IEnumerable<Match> matches) =>
        matches.OrderBy(m => m.I).ThenBy(m => m.J).ToList();
}
