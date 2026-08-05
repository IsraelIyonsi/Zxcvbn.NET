using System;
using System.Collections.Generic;
using System.IO;
using System.IO.Compression;
using System.Linq;
using System.Reflection;
using System.Text;

namespace Zxcvbn.Internal.Data;

internal static class EmbeddedData
{
    private static readonly Assembly Asm = typeof(EmbeddedData).Assembly;

    internal static string ReadGzipText(string resourceSuffix)
    {
        using Stream stream = OpenResource(resourceSuffix);
        using var gzip = new GZipStream(stream, CompressionMode.Decompress);
        using var reader = new StreamReader(gzip, Encoding.UTF8);
        return reader.ReadToEnd();
    }

    internal static IReadOnlyList<string> ReadWordList(string dictionaryName)
    {
        string text = ReadGzipText($"dict.{dictionaryName}.txt.gz");
        // Split on both line endings so a resource re-gzipped on Windows cannot leave stray
        // carriage returns on every word.
        return text.Split(new[] { "\r\n", "\n" }, StringSplitOptions.None);
    }

    private static Stream OpenResource(string resourceSuffix)
    {
        string? name = Asm
            .GetManifestResourceNames()
            .FirstOrDefault(n => n.EndsWith(resourceSuffix, StringComparison.Ordinal));
        if (name is null)
        {
            throw new InvalidOperationException($"Embedded resource '{resourceSuffix}' was not found.");
        }

        return Asm.GetManifestResourceStream(name)
            ?? throw new InvalidOperationException($"Embedded resource stream '{name}' could not be opened.");
    }
}
