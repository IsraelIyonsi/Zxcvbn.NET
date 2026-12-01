using System.Collections.Generic;
using System.IO;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Zxcvbn.Tests;

public sealed class OracleSequenceEntry
{
    [JsonPropertyName("pattern")] public string Pattern { get; set; } = string.Empty;
    [JsonPropertyName("i")] public int I { get; set; }
    [JsonPropertyName("j")] public int J { get; set; }
    [JsonPropertyName("token")] public string Token { get; set; } = string.Empty;
}

public sealed class OracleFeedback
{
    [JsonPropertyName("warning")] public string? Warning { get; set; }
    [JsonPropertyName("suggestions")] public List<string> Suggestions { get; set; } = new();
}

public sealed class OracleCase
{
    [JsonPropertyName("password")] public string Password { get; set; } = string.Empty;
    [JsonPropertyName("userInputs")] public List<string>? UserInputs { get; set; }
    [JsonPropertyName("score")] public int Score { get; set; }
    [JsonPropertyName("guesses")] public double Guesses { get; set; }
    [JsonPropertyName("guessesLog10")] public double GuessesLog10 { get; set; }
    [JsonPropertyName("sequence")] public List<OracleSequenceEntry> Sequence { get; set; } = new();
    [JsonPropertyName("feedback")] public OracleFeedback Feedback { get; set; } = new();
}

public sealed class OracleData
{
    [JsonPropertyName("main")] public List<OracleCase> Main { get; set; } = new();
    [JsonPropertyName("userInputs")] public List<OracleCase> UserInputs { get; set; } = new();
}

public static class OracleFixtures
{
    private static readonly OracleData Data = Load("oracle.json");
    private static readonly OracleData LargeData = Load("oracle_large.json");
    private static readonly OracleData NonAsciiData = Load("oracle_nonascii.json");
    private static readonly OracleData PortugueseBrazilData = Load("oracle_pt_br.json");
    private static readonly OracleData SpanishData = Load("oracle_es.json");

    public static IReadOnlyList<OracleCase> Main => Data.Main;

    public static IReadOnlyList<OracleCase> UserInputs => Data.UserInputs;

    public static IReadOnlyList<OracleCase> Large => LargeData.Main;

    public static IReadOnlyList<OracleCase> NonAscii => NonAsciiData.Main;

    public static IReadOnlyList<OracleCase> PortugueseBrazil => PortugueseBrazilData.Main;

    public static IReadOnlyList<OracleCase> Spanish => SpanishData.Main;

    private static OracleData Load(string fileName)
    {
        string path = Path.Combine(AppContext.BaseDirectory, "TestData", fileName);
        string json = File.ReadAllText(path);
        return JsonSerializer.Deserialize<OracleData>(json)
            ?? throw new InvalidDataException("Failed to load oracle fixtures.");
    }
}
