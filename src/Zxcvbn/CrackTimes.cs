namespace Zxcvbn;

/// <summary>
/// Estimated time, in seconds, to crack the password under four attack scenarios.
/// </summary>
public readonly struct CrackTimesSeconds
{
    /// <summary>Online attack against a rate-limited endpoint, 100 guesses per hour.</summary>
    public double OnlineThrottling100PerHour { get; init; }

    /// <summary>Online attack against an unthrottled endpoint, 10 guesses per second.</summary>
    public double OnlineNoThrottling10PerSecond { get; init; }

    /// <summary>Offline attack against a slow hash (bcrypt, scrypt, PBKDF2), 10,000 guesses per second.</summary>
    public double OfflineSlowHashing1e4PerSecond { get; init; }

    /// <summary>Offline attack against a fast hash, 10 billion guesses per second.</summary>
    public double OfflineFastHashing1e10PerSecond { get; init; }
}

/// <summary>
/// Human-readable crack-time estimates for the four attack scenarios, for example
/// "3 hours" or "centuries".
/// </summary>
public readonly struct CrackTimesDisplay
{
    /// <summary>Online attack against a rate-limited endpoint, 100 guesses per hour.</summary>
    public string OnlineThrottling100PerHour { get; init; }

    /// <summary>Online attack against an unthrottled endpoint, 10 guesses per second.</summary>
    public string OnlineNoThrottling10PerSecond { get; init; }

    /// <summary>Offline attack against a slow hash (bcrypt, scrypt, PBKDF2), 10,000 guesses per second.</summary>
    public string OfflineSlowHashing1e4PerSecond { get; init; }

    /// <summary>Offline attack against a fast hash, 10 billion guesses per second.</summary>
    public string OfflineFastHashing1e10PerSecond { get; init; }
}
