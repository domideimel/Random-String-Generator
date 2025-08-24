using System.Text;

namespace RandomStringGenerator;

public record struct GenerationProperties(int Length, bool Lower, bool Upper, bool Number, bool Symbol);

public class RandomString
{
    private readonly Random _rng = Random.Shared;
    private readonly string[] _symbols = CreateSymbols();

    private static string[] CreateSymbols()
    {
        // ASCII punctuation ranges: 33–47, 58–64, 91–96, 123–126
        var symbols = new List<string>(32);

        AddRange(33, 47);
        AddRange(58, 64);
        AddRange(91, 96);
        AddRange(123, 126);

        return symbols.ToArray();

        void AddRange(int start, int endInclusive)
        {
            for (var code = start; code <= endInclusive; code++) symbols.Add(((char)code).ToString());
        }
    }

    public string Generate(GenerationProperties props)
    {
        // If no types are selected, return empty string
        if (props is { Lower: false, Upper: false, Number: false, Symbol: false })
            return string.Empty;

        // Build the set of generators based on selected types
        var generators = new List<Func<string>>(4);
        if (props.Lower) generators.Add(() => GetRandomChar(97, 122)); // a-z
        if (props.Upper) generators.Add(() => GetRandomChar(65, 90)); // A-Z
        if (props.Number) generators.Add(() => GetRandomChar(48, 57)); // 0-9
        if (props.Symbol) generators.Add(GetRandomSymbol);

        var sb = new StringBuilder(props.Length);
        for (var i = 0; i < props.Length; i++)
        {
            var pick = generators[_rng.Next(generators.Count)];
            sb.Append(pick());
        }

        return sb.ToString();
    }

    private string GetRandomChar(int start, int endInclusive)
    {
        return ((char)_rng.Next(start, endInclusive + 1)).ToString();
    }

    private string GetRandomSymbol()
    {
        return _symbols[_rng.Next(0, _symbols.Length)];
    }
}