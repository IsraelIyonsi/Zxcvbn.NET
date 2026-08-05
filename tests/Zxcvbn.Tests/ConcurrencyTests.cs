using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Zxcvbn.Tests;

public sealed class ConcurrencyTests
{
    [Fact]
    public void ConcurrentEvaluate_IsThreadSafeAndConsistent()
    {
        var analyzer = new ZxcvbnAnalyzer();
        string[] passwords =
        {
            "correcthorsebatterystaple", "Tr0ub4dour&3", "qwerty123", "p@ssw0rd",
            "12/12/2012", "onetwothree", "aaaaaa", "MyStr0ng!Pass2024", "zxcvbn", "hello world foo",
        };

        // single-threaded baseline
        Dictionary<string, double> baseline = passwords.ToDictionary(p => p, p => analyzer.Evaluate(p).Guesses);

        var results = new ConcurrentBag<(string Password, double Guesses)>();
        Parallel.For(0, 16 * passwords.Length, new ParallelOptions { MaxDegreeOfParallelism = 16 }, i =>
        {
            string p = passwords[i % passwords.Length];
            results.Add((p, analyzer.Evaluate(p).Guesses));
        });

        foreach ((string password, double guesses) in results)
        {
            Assert.Equal(baseline[password], guesses);
        }
    }
}
