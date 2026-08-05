using System;
using System.Collections.Generic;

namespace Zxcvbn.Internal.Scoring;

internal static class GuessEstimator
{
    private const int MinSubmatchSingle = Constants.MinSubmatchGuessesSingleChar;
    private const int MinSubmatchMulti = Constants.MinSubmatchGuessesMultiChar;

    // Estimates and caches the guesses for a match. The cache lives on the match instance, so
    // this is safe for concurrent evaluations (each evaluation builds its own match objects).
    internal static Match Estimate(ZxcvbnConfig config, Match match, int passwordLength)
    {
        if (match.GuessesComputed)
        {
            return match;
        }

        double minGuesses = GetMinGuesses(match, passwordLength);
        double guesses = Score(config, match);
        double matchGuesses = Math.Max(guesses, minGuesses);
        match.Guesses = matchGuesses;
        match.GuessesLog10 = ScoringUtils.Log10(matchGuesses);
        match.GuessesComputed = true;
        return match;
    }

    private static double GetMinGuesses(Match match, int passwordLength)
    {
        double minGuesses = 1;
        if (match.Token.Length < passwordLength)
        {
            minGuesses = match.Token.Length == 1 ? MinSubmatchSingle : MinSubmatchMulti;
        }

        return minGuesses;
    }

    private static double Score(ZxcvbnConfig config, Match match)
    {
        return match switch
        {
            BruteforceMatch m => Bruteforce(m),
            DateMatch m => Date(m),
            DictionaryMatch m => Dictionary(m),
            RegexMatch m => Regex(m),
            RepeatMatch m => m.BaseGuesses * m.RepeatCount,
            SequenceMatch m => Sequence(m),
            SpatialMatch m => Spatial(config, m),
            SeparatorMatch => Constants.SeparatorCharCount,
            WordSequenceMatch m => WordSequence(m),
            _ => 0,
        };
    }

    private static double Bruteforce(BruteforceMatch match)
    {
        double guesses = Math.Pow(Constants.BruteforceCardinality, match.Token.Length);
        if (double.IsPositiveInfinity(guesses))
        {
            guesses = double.MaxValue;
        }

        double minGuesses = match.Token.Length == 1 ? MinSubmatchSingle + 1 : MinSubmatchMulti + 1;
        return Math.Max(guesses, minGuesses);
    }

    private static double Date(DateMatch match)
    {
        double yearSpace = Math.Max(Math.Abs(match.Year - Constants.ReferenceYear), Constants.MinYearSpace);
        double guesses = yearSpace * 365;
        if (!string.IsNullOrEmpty(match.Separator))
        {
            guesses *= 4;
        }

        return guesses;
    }

    private static double Regex(RegexMatch match)
    {
        if (match.RegexName == "recentYear")
        {
            // The recentYear regex is ASCII-digit-only, so this always parses; the guard is
            // defensive so a future regex change can never throw here.
            int year = int.TryParse(
                match.Token, System.Globalization.NumberStyles.None, System.Globalization.CultureInfo.InvariantCulture, out int parsed)
                ? parsed
                : Constants.ReferenceYear;
            return Math.Max(Math.Abs(year - Constants.ReferenceYear), Constants.MinYearSpace);
        }

        return 0;
    }

    private static double Sequence(SequenceMatch match)
    {
        char firstChr = match.Token[0];
        double baseGuesses;
        if (firstChr is 'a' or 'A' or 'z' or 'Z' or '0' or '1' or '9')
        {
            baseGuesses = 4;
        }
        else if (firstChr is >= '0' and <= '9')
        {
            // ASCII digits only, matching zxcvbn-ts's /\d/ (which is ASCII in JavaScript).
            baseGuesses = 10;
        }
        else
        {
            baseGuesses = 26;
        }

        if (!match.Ascending)
        {
            baseGuesses *= 2;
        }

        return baseGuesses * match.Token.Length;
    }

    private static double WordSequence(WordSequenceMatch match)
    {
        double baseGuesses = ScoringUtils.Factorial(match.WordCount);
        double lengthPenalty = Math.Pow(2, match.WordCount - 2);
        return baseGuesses * lengthPenalty;
    }

    private static double Dictionary(DictionaryMatch match)
    {
        double baseGuesses = match.Rank;
        double uppercaseVariations = UppercaseVariations(match.Token);
        double l33tVariations = L33tVariations(match);
        double reversedVariations = match.Reversed ? 2 : 1;

        double calculation;
        if (match.DictionaryName == "diceware")
        {
            calculation = Math.Pow(6, 5) / 2;
        }
        else
        {
            calculation = baseGuesses * uppercaseVariations * l33tVariations * reversedVariations;
        }

        match.BaseGuesses = baseGuesses;
        match.UppercaseVariations = uppercaseVariations;
        match.L33tVariations = l33tVariations;
        return calculation;
    }

    private static double UppercaseVariations(string word)
    {
        string cleanedWord = Constants.AlphaInverted.Replace(word, string.Empty);
        if (Constants.AllLowerInverted.IsMatch(cleanedWord) || cleanedWord.ToLowerInvariant() == cleanedWord)
        {
            return 1;
        }

        if (Constants.StartUpper.IsMatch(cleanedWord)
            || Constants.EndUpper.IsMatch(cleanedWord)
            || Constants.AllUpperInverted.IsMatch(cleanedWord))
        {
            return 2;
        }

        int upperCaseCount = CountMatches(cleanedWord, Constants.OneUpper);
        int lowerCaseCount = CountMatches(cleanedWord, Constants.OneLower);
        double variations = 0;
        int variationLength = Math.Min(upperCaseCount, lowerCaseCount);
        for (int i = 1; i <= variationLength; i += 1)
        {
            variations += ScoringUtils.NCk(upperCaseCount + lowerCaseCount, i);
        }

        return variations;
    }

    private static double L33tVariations(DictionaryMatch match)
    {
        if (!match.L33t)
        {
            return 1;
        }

        double variations = 1;
        string tokenLower = match.Token.ToLowerInvariant();
        foreach (L33tSubstitution sub in match.Subs)
        {
            int subbedCount = CountSubstring(tokenLower, sub.Substitution);
            int unsubbedCount = CountSubstring(tokenLower, sub.Letter);
            if (subbedCount == 0 || unsubbedCount == 0)
            {
                variations *= 2;
            }
            else
            {
                int p = Math.Min(unsubbedCount, subbedCount);
                double possibilities = 0;
                for (int i = 1; i <= p; i += 1)
                {
                    possibilities += ScoringUtils.NCk(unsubbedCount + subbedCount, i);
                }

                variations *= possibilities;
            }
        }

        return variations;
    }

    private static double Spatial(ZxcvbnConfig config, SpatialMatch match)
    {
        IReadOnlyDictionary<string, string?[]> graphEntry = config.Graphs[match.Graph];
        double startingPosition = graphEntry.Count;
        double averageDegree = CalcAverageDegree(graphEntry);
        double guesses = 0;
        int tokenLength = match.Token.Length;
        for (int i = 2; i <= tokenLength; i += 1)
        {
            int possibleTurns = Math.Min(match.Turns, i - 1);
            for (int j = 1; j <= possibleTurns; j += 1)
            {
                guesses += ScoringUtils.NCk(i - 1, j - 1) * startingPosition * Math.Pow(averageDegree, j);
            }
        }

        if (match.ShiftedCount != 0)
        {
            int unShiftedCount = match.Token.Length - match.ShiftedCount;
            if (unShiftedCount == 0)
            {
                guesses *= 2;
            }
            else
            {
                double shiftedVariations = 0;
                for (int i = 1; i <= Math.Min(match.ShiftedCount, unShiftedCount); i += 1)
                {
                    shiftedVariations += ScoringUtils.NCk(match.ShiftedCount + unShiftedCount, i);
                }

                guesses *= shiftedVariations;
            }
        }

        return Math.Round(guesses, MidpointRounding.AwayFromZero);
    }

    private static double CalcAverageDegree(IReadOnlyDictionary<string, string?[]> graph)
    {
        double average = 0;
        foreach (KeyValuePair<string, string?[]> entry in graph)
        {
            foreach (string? neighbor in entry.Value)
            {
                if (!string.IsNullOrEmpty(neighbor))
                {
                    average += 1;
                }
            }
        }

        average /= graph.Count;
        return average;
    }

    private static int CountMatches(string text, System.Text.RegularExpressions.Regex regex)
    {
        int count = 0;
        foreach (char c in text)
        {
            if (regex.IsMatch(c.ToString()))
            {
                count += 1;
            }
        }

        return count;
    }

    private static int CountSubstring(string text, string substring)
    {
        if (substring.Length == 0)
        {
            return 0;
        }

        int count = 0;
        int pos = text.IndexOf(substring, StringComparison.Ordinal);
        while (pos >= 0)
        {
            count += 1;
            pos = text.IndexOf(substring, pos + substring.Length, StringComparison.Ordinal);
        }

        return count;
    }
}
