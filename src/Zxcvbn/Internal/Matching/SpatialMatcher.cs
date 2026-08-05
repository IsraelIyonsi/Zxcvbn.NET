using System.Collections.Generic;
using System.Text.RegularExpressions;

namespace Zxcvbn.Internal.Matching;

internal sealed class SpatialMatcher
{
    private static readonly Regex ShiftedRx = new(
        "[~!@#$%^&*()_+QWERTYUIOP{}|ASDFGHJKL:\"ZXCVBNM<>?]", RegexOptions.Compiled);

    private readonly ZxcvbnConfig _config;

    internal SpatialMatcher(ZxcvbnConfig config) => _config = config;

    internal List<Match> Match(string password)
    {
        var matches = new List<Match>();
        foreach (KeyValuePair<string, IReadOnlyDictionary<string, string?[]>> graph in _config.Graphs)
        {
            matches.AddRange(Helper(password, graph.Value, graph.Key));
        }

        return MatchOrdering.Sorted(matches);
    }

    private static int CheckIfShifted(string graphName, string password, int index)
    {
        if (!graphName.Contains("keypad") && ShiftedRx.IsMatch(password[index].ToString()))
        {
            return 1;
        }

        return 0;
    }

    private static List<Match> Helper(string password, IReadOnlyDictionary<string, string?[]> graph, string graphName)
    {
        var matches = new List<Match>();
        int i = 0;
        int passwordLength = password.Length;
        while (i < passwordLength - 1)
        {
            int j = i + 1;
            int lastDirection = -2;
            bool hasLastDirection = false;
            int turns = 0;
            int shiftedCount = CheckIfShifted(graphName, password, i);
            while (true)
            {
                char prevChar = password[j - 1];
                string?[] adjacents = graph.TryGetValue(prevChar.ToString(), out string?[]? adj) ? adj : System.Array.Empty<string?>();
                bool found = false;
                int curDirection = -1;
                if (j < passwordLength)
                {
                    char curChar = password[j];
                    for (int k = 0; k < adjacents.Length; k += 1)
                    {
                        string? adjacent = adjacents[k];
                        curDirection += 1;
                        if (adjacent is null)
                        {
                            continue;
                        }

                        int adjacentIndex = adjacent.IndexOf(curChar);
                        if (adjacentIndex == -1)
                        {
                            continue;
                        }

                        found = true;
                        if (adjacentIndex == 1)
                        {
                            shiftedCount += 1;
                        }

                        if (!hasLastDirection || lastDirection != curDirection)
                        {
                            turns += 1;
                            lastDirection = curDirection;
                            hasLastDirection = true;
                        }

                        break;
                    }
                }

                if (found)
                {
                    j += 1;
                }
                else
                {
                    if (j - i > 2)
                    {
                        matches.Add(new SpatialMatch
                        {
                            I = i,
                            J = j - 1,
                            Token = password.Substring(i, j - i),
                            Graph = graphName,
                            Turns = turns,
                            ShiftedCount = shiftedCount,
                        });
                    }

                    i = j;
                    break;
                }
            }
        }

        return matches;
    }
}
