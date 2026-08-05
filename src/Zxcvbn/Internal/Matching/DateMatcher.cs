using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text.RegularExpressions;

namespace Zxcvbn.Internal.Matching;

internal sealed class DateMatcher
{
    // Digit classes are written as [0-9] rather than \d. In .NET, \d matches the entire
    // Unicode Nd category (full-width, Arabic-Indic, Devanagari, and so on), but zxcvbn-ts's
    // JavaScript \d is ASCII-only. Matching non-ASCII digits here would both diverge from the
    // reference and feed non-ASCII digit runs into integer parsing.
    private static readonly Regex WithSeparator =
        new(@"^([0-9]{1,4})([\s/\\_.-])([0-9]{1,2})\2([0-9]{1,4})$", RegexOptions.Compiled);

    private static readonly Regex NoSeparator = new(@"^[0-9]{4,8}$", RegexOptions.Compiled);

    // Defensive: the regexes above already guarantee ASCII digits, but parsing through this
    // helper means a stray non-ASCII digit can never throw, only fail the match.
    private static bool TryParseAsciiInt(string s, out int value) =>
        int.TryParse(s, NumberStyles.None, CultureInfo.InvariantCulture, out value);

    private readonly struct Dmy
    {
        internal Dmy(int year, int month, int day)
        {
            Year = year;
            Month = month;
            Day = day;
        }

        internal int Year { get; }
        internal int Month { get; }
        internal int Day { get; }
    }

    internal List<Match> Match(string password)
    {
        var matches = new List<DateMatch>();
        matches.AddRange(GetMatchesWithoutSeparator(password));
        matches.AddRange(GetMatchesWithSeparator(password));
        return MatchOrdering.Sorted(FilterNoise(matches));
    }

    private List<DateMatch> GetMatchesWithSeparator(string password)
    {
        var matches = new List<DateMatch>();
        for (int i = 0; i <= Math.Abs(password.Length - 6); i += 1)
        {
            for (int j = i + 5; j <= i + 9; j += 1)
            {
                if (j >= password.Length)
                {
                    break;
                }

                string token = password.Substring(i, j - i + 1);
                System.Text.RegularExpressions.Match regexMatch = WithSeparator.Match(token);
                if (!regexMatch.Success)
                {
                    continue;
                }

                if (!TryParseAsciiInt(regexMatch.Groups[1].Value, out int p1)
                    || !TryParseAsciiInt(regexMatch.Groups[3].Value, out int p3)
                    || !TryParseAsciiInt(regexMatch.Groups[4].Value, out int p4))
                {
                    continue;
                }

                Dmy? dmy = MapIntegersToDayMonthYear(new[] { p1, p3, p4 });
                if (dmy is { } value)
                {
                    matches.Add(new DateMatch
                    {
                        I = i,
                        J = j,
                        Token = token,
                        Separator = regexMatch.Groups[2].Value,
                        Year = value.Year,
                        Month = value.Month,
                        Day = value.Day,
                    });
                }
            }
        }

        return matches;
    }

    private List<DateMatch> GetMatchesWithoutSeparator(string password)
    {
        var matches = new List<DateMatch>();
        for (int i = 0; i <= Math.Abs(password.Length - 4); i += 1)
        {
            for (int j = i + 3; j <= i + 7; j += 1)
            {
                if (j >= password.Length)
                {
                    break;
                }

                string token = password.Substring(i, j - i + 1);
                if (!NoSeparator.IsMatch(token))
                {
                    continue;
                }

                var candidates = new List<Dmy>();
                foreach (int[] split in Constants.DateSplits[token.Length])
                {
                    int k = split[0];
                    int l = split[1];
                    if (!TryParseAsciiInt(token.Substring(0, k), out int a)
                        || !TryParseAsciiInt(token.Substring(k, l - k), out int b)
                        || !TryParseAsciiInt(token.Substring(l), out int c))
                    {
                        continue;
                    }

                    Dmy? dmy = MapIntegersToDayMonthYear(new[] { a, b, c });
                    if (dmy is { } value)
                    {
                        candidates.Add(value);
                    }
                }

                if (candidates.Count == 0)
                {
                    continue;
                }

                Dmy best = candidates[0];
                int minDistance = Metric(candidates[0]);
                for (int c = 1; c < candidates.Count; c += 1)
                {
                    int distance = Metric(candidates[c]);
                    if (distance < minDistance)
                    {
                        best = candidates[c];
                        minDistance = distance;
                    }
                }

                matches.Add(new DateMatch
                {
                    I = i,
                    J = j,
                    Token = token,
                    Separator = string.Empty,
                    Year = best.Year,
                    Month = best.Month,
                    Day = best.Day,
                });
            }
        }

        return matches;
    }

    private static int Metric(Dmy candidate) => Math.Abs(candidate.Year - Constants.ReferenceYear);

    private static List<Match> FilterNoise(List<DateMatch> matches)
    {
        var result = new List<Match>();
        foreach (DateMatch match in matches)
        {
            bool isSubmatch = false;
            foreach (DateMatch other in matches)
            {
                if (ReferenceEquals(match, other))
                {
                    continue;
                }

                if (other.I <= match.I && other.J >= match.J)
                {
                    isSubmatch = true;
                    break;
                }
            }

            if (!isSubmatch)
            {
                result.Add(match);
            }
        }

        return result;
    }

    private Dmy? MapIntegersToDayMonthYear(int[] integers)
    {
        if (integers[1] > 31 || integers[1] <= 0)
        {
            return null;
        }

        int over12 = 0;
        int over31 = 0;
        int under1 = 0;
        foreach (int value in integers)
        {
            if ((value > 99 && value < Constants.DateMinYear) || value > Constants.DateMaxYear)
            {
                return null;
            }

            if (value > 31)
            {
                over31 += 1;
            }

            if (value > 12)
            {
                over12 += 1;
            }

            if (value <= 0)
            {
                under1 += 1;
            }
        }

        if (over31 >= 2 || over12 == 3 || under1 >= 2)
        {
            return null;
        }

        return GetDayMonth(integers);
    }

    private Dmy? GetDayMonth(int[] integers)
    {
        // first look for a four-digit year: yyyy + daymonth or daymonth + yyyy.
        // year last
        {
            int y = integers[2];
            if (Constants.DateMinYear <= y && y <= Constants.DateMaxYear)
            {
                (int Day, int Month)? dm = MapIntegersToDayMonth(new[] { integers[0], integers[1] });
                if (dm is { } value)
                {
                    return new Dmy(y, value.Month, value.Day);
                }

                return null;
            }
        }

        // year first
        {
            int y = integers[0];
            if (Constants.DateMinYear <= y && y <= Constants.DateMaxYear)
            {
                (int Day, int Month)? dm = MapIntegersToDayMonth(new[] { integers[1], integers[2] });
                if (dm is { } value)
                {
                    return new Dmy(y, value.Month, value.Day);
                }

                return null;
            }
        }

        // no four-digit year: two-digit years are the most flexible int to match.
        {
            int y = integers[2];
            (int Day, int Month)? dm = MapIntegersToDayMonth(new[] { integers[0], integers[1] });
            if (dm is { } value)
            {
                return new Dmy(TwoToFourDigitYear(y), value.Month, value.Day);
            }
        }

        {
            int y = integers[0];
            (int Day, int Month)? dm = MapIntegersToDayMonth(new[] { integers[1], integers[2] });
            if (dm is { } value)
            {
                return new Dmy(TwoToFourDigitYear(y), value.Month, value.Day);
            }
        }

        return null;
    }

    private static (int Day, int Month)? MapIntegersToDayMonth(int[] integers)
    {
        int[][] temp =
        {
            new[] { integers[0], integers[1] },
            new[] { integers[1], integers[0] },
        };

        foreach (int[] data in temp)
        {
            int day = data[0];
            int month = data[1];
            if (day >= 1 && day <= 31 && month >= 1 && month <= 12)
            {
                return (day, month);
            }
        }

        return null;
    }

    private static int TwoToFourDigitYear(int year)
    {
        if (year > 99)
        {
            return year;
        }

        if (year > 50)
        {
            return year + 1900;
        }

        return year + 2000;
    }
}
