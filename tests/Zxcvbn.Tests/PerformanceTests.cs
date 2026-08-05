using System;
using System.Diagnostics;
using System.IO;
using System.Linq;

namespace Zxcvbn.Tests;

public sealed class PerformanceTests
{
    private static readonly ZxcvbnAnalyzer Analyzer = new();

    [Fact]
    public void TypicalEvaluation_IsFast()
    {
        string[] sample =
        {
            "Tr0ub4dour&3", "correcthorsebatterystaple", "P@ssw0rd123!", "qwertyuiop",
            "MyBank2024Login!", "helloworld", "12/12/2012", "sup3rs3cr3t",
        };

        // warm up (first call also triggers lazy dictionary load)
        foreach (string p in sample)
        {
            Analyzer.Evaluate(p);
        }

        const int iterations = 2000;
        var sw = Stopwatch.StartNew();
        for (int i = 0; i < iterations; i += 1)
        {
            Analyzer.Evaluate(sample[i % sample.Length]);
        }

        sw.Stop();
        double perEvalMs = sw.Elapsed.TotalMilliseconds / iterations;
        double perSecond = 1000.0 / perEvalMs;

        File.WriteAllText(
            Path.Combine(AppContext.BaseDirectory, "perf-stats.txt"),
            $"per-eval={perEvalMs:F4} ms; throughput={perSecond:F0} evals/sec over {iterations} iterations\n");

        Assert.True(perEvalMs < 10.0, $"typical evaluation averaged {perEvalMs:F3} ms, expected sub-10ms");
    }

    [Fact]
    public void MaxLengthPassword_EvaluatesWithinBudget()
    {
        // pathological repetitive input at the length cap must still be quick.
        string worst = string.Concat(Enumerable.Repeat("aA1!", 64)); // 256 chars
        Analyzer.Evaluate(worst); // warm

        var sw = Stopwatch.StartNew();
        Analyzer.Evaluate(worst);
        sw.Stop();

        Assert.True(sw.Elapsed.TotalMilliseconds < 1000, $"max-length evaluation took {sw.ElapsedMilliseconds} ms");
    }
}
