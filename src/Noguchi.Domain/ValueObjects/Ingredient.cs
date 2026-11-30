using System.Globalization;
using System.Text;

namespace Noguchi.Domain.ValueObjects;

public sealed class Ingredient : IEquatable<Ingredient>
{
    public string Name { get; }
    public string NormalizedName { get; }

    public Ingredient(string name)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(name);

        Name = name.Trim();
        NormalizedName = Normalize(Name);
    }

    private static string Normalize(string value)
    {
        var normalized = value
            .Trim()
            .ToLowerInvariant()
            .Normalize(NormalizationForm.FormD);

        var result = new StringBuilder();

        foreach (var character in normalized)
        {
            var category = CharUnicodeInfo.GetUnicodeCategory(character);

            if (category != UnicodeCategory.NonSpacingMark)
                result.Append(character);
        }

        return result.ToString()
            .Normalize(NormalizationForm.FormC);
    }

    public bool Equals(Ingredient? other)
    {
        return other is not null && NormalizedName == other.NormalizedName;
    }

    public override bool Equals(object? obj)
    {
        return obj is Ingredient other && Equals(other);
    }

    public override int GetHashCode()
    {
        return StringComparer.Ordinal.GetHashCode(NormalizedName);
    }

    public override string ToString() => Name;
}
