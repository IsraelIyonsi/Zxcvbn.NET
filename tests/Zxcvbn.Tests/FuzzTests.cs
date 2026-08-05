using System;
using System.Text;

namespace Zxcvbn.Tests;

public sealed class FuzzTests
{
    private static readonly ZxcvbnAnalyzer Analyzer = new();

    [Fact]
    public void HostileInputs_NeverThrow()
    {
        var rng = new Random(20260805);
        for (int i = 0; i < 1000; i += 1)
        {
            string input = GenerateHostileString(rng);
            Result result = Analyzer.Evaluate(input);
            // basic invariants always hold
            Assert.InRange(result.Score, 0, 4);
            Assert.True(result.Guesses >= 1);
        }
    }

    // The two lone-surrogate cases are separate [Fact]s: as [InlineData] both render to the
    // same replacement character in the xUnit test id and collapse into a single test.
    [Fact]
    public void LoneHighSurrogate_DoesNotThrow() => Assert.InRange(Analyzer.Evaluate("\uD800").Score, 0, 4);

    [Fact]
    public void LoneLowSurrogate_DoesNotThrow() => Assert.InRange(Analyzer.Evaluate("\uDC00").Score, 0, 4);

    [Theory]
    [InlineData("\uD800\uD800")]           // two high surrogates
    [InlineData("\0\0\0")]                 // null chars
    [InlineData("😀😀😀😀")]                // emoji (surrogate pairs)
    [InlineData("👨‍👩‍👧‍👦")]                // ZWJ family sequence
    [InlineData("\t\n\r\f\v")]             // whitespace controls
    [InlineData("日本語のパスワード")]        // CJK
    [InlineData("العربية")]                // RTL
    public void KnownEdgeCases_DoNotThrow(string input)
    {
        Result result = Analyzer.Evaluate(input);
        Assert.InRange(result.Score, 0, 4);
    }

    [Fact]
    public void TenThousandCharString_DoesNotThrow()
    {
        var sb = new StringBuilder();
        var rng = new Random(42);
        for (int i = 0; i < 10000; i += 1)
        {
            sb.Append((char)rng.Next(32, 127));
        }

        Result result = Analyzer.Evaluate(sb.ToString());
        Assert.Equal(256, result.Password.Length);
    }

    private static string GenerateHostileString(Random rng)
    {
        int length = rng.Next(0, 40);
        var sb = new StringBuilder(length);
        for (int i = 0; i < length; i += 1)
        {
            int choice = rng.Next(6);
            sb.Append(choice switch
            {
                1 => (char)rng.Next(0x20, 0x7f),     // ascii printable
                2 => (char)rng.Next(0x80, 0x500),    // latin/greek/cyrillic
                3 => (char)rng.Next(0xD800, 0xE000), // surrogate range (often lone)
                4 => (char)rng.Next(0x3000, 0x9fff), // CJK
                _ => (char)rng.Next(0, 0xffff),      // anything in the BMP
            });
        }

        return sb.ToString();
    }
}
