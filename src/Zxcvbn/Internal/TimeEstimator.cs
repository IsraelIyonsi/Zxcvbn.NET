using System;
using System.Collections.Generic;

namespace Zxcvbn.Internal;

internal static class TimeEstimator
{
    private const double Second = 1;
    private const double Minute = Second * 60;
    private const double Hour = Minute * 60;
    private const double Day = Hour * 24;
    private const double Month = Day * 31;
    private const double Year = Month * 12;
    private const double Century = Year * 100;

    private static readonly (string Name, double Seconds)[] Times =
    {
        ("second", Second),
        ("minute", Minute),
        ("hour", Hour),
        ("day", Day),
        ("month", Month),
        ("year", Year),
        ("century", Century),
    };

    internal readonly struct Estimate
    {
        internal CrackTimesSeconds Seconds { get; init; }
        internal CrackTimesDisplay Display { get; init; }
        internal int Score { get; init; }
    }

    internal static Estimate EstimateAttackTimes(double guesses, ZxcvbnTranslations t)
    {
        double online100PerHour = guesses / (100.0 / 3600.0);
        double online10PerSecond = guesses / 10.0;
        double offline1e4 = guesses / 1e4;
        double offline1e10 = guesses / 1e10;

        return new Estimate
        {
            Seconds = new CrackTimesSeconds
            {
                OnlineThrottling100PerHour = online100PerHour,
                OnlineNoThrottling10PerSecond = online10PerSecond,
                OfflineSlowHashing1e4PerSecond = offline1e4,
                OfflineFastHashing1e10PerSecond = offline1e10,
            },
            Display = new CrackTimesDisplay
            {
                OnlineThrottling100PerHour = DisplayTime(online100PerHour, t),
                OnlineNoThrottling10PerSecond = DisplayTime(online10PerSecond, t),
                OfflineSlowHashing1e4PerSecond = DisplayTime(offline1e4, t),
                OfflineFastHashing1e10PerSecond = DisplayTime(offline1e10, t),
            },
            Score = GuessesToScore(guesses),
        };
    }

    private static int GuessesToScore(double guesses)
    {
        const int delta = 5;
        if (guesses < 1e3 + delta)
        {
            return 0;
        }

        if (guesses < 1e6 + delta)
        {
            return 1;
        }

        if (guesses < 1e8 + delta)
        {
            return 2;
        }

        if (guesses < 1e10 + delta)
        {
            return 3;
        }

        return 4;
    }

    private static string DisplayTime(double seconds, ZxcvbnTranslations t)
    {
        string displayStr = "centuries";
        double? baseValue = null;

        int foundIndex = -1;
        for (int i = 0; i < Times.Length; i += 1)
        {
            if (seconds < Times[i].Seconds)
            {
                foundIndex = i;
                break;
            }
        }

        if (foundIndex > -1)
        {
            displayStr = Times[foundIndex - 1 < 0 ? 0 : foundIndex - 1].Name;
            if (foundIndex != 0)
            {
                baseValue = Math.Round(seconds / Times[foundIndex - 1].Seconds, MidpointRounding.AwayFromZero);
            }
            else
            {
                displayStr = "ltSecond";
            }
        }

        return Translate(displayStr, baseValue, t);
    }

    private static string Translate(string displayStr, double? value, ZxcvbnTranslations t)
    {
        string key = displayStr;
        if (value is not null && value != 1)
        {
            key += "s";
        }

        string template = t.TimeEstimation[key];
        if (value is null)
        {
            return template;
        }

        return template.Replace("{base}", value.Value.ToString("0", System.Globalization.CultureInfo.InvariantCulture));
    }
}
