using System.Globalization;
using System.Text;

namespace Presentation.Common.Helpers;

public static class VietnameseStringHelper
{
    public static string NormalizeForComparison(string? value)
    {
        if (string.IsNullOrWhiteSpace(value))
        {
            return string.Empty;
        }

        var decomposed = value.Normalize(NormalizationForm.FormD);
        var builder = new StringBuilder(decomposed.Length);
        var hasPendingWhitespace = false;

        foreach (var character in decomposed)
        {
            var unicodeCategory = CharUnicodeInfo.GetUnicodeCategory(character);
            if (unicodeCategory is UnicodeCategory.NonSpacingMark
                or UnicodeCategory.SpacingCombiningMark
                or UnicodeCategory.EnclosingMark)
            {
                continue;
            }

            var normalizedCharacter = character switch
            {
                'Đ' => 'D',
                'đ' => 'd',
                _ => character
            };

            if (char.IsWhiteSpace(normalizedCharacter))
            {
                hasPendingWhitespace = builder.Length > 0;
                continue;
            }

            if (hasPendingWhitespace)
            {
                builder.Append(' ');
                hasPendingWhitespace = false;
            }

            builder.Append(char.ToLowerInvariant(normalizedCharacter));
        }

        return builder.ToString().Normalize(NormalizationForm.FormC);
    }

    public static bool ContainsNormalized(string? source, string? value)
    {
        var normalizedValue = NormalizeForComparison(value);
        if (normalizedValue.Length == 0)
        {
            return false;
        }

        return NormalizeForComparison(source)
            .Contains(normalizedValue, StringComparison.Ordinal);
    }

    public static bool EqualsNormalized(string? left, string? right)
    {
        var normalizedLeft = NormalizeForComparison(left);
        var normalizedRight = NormalizeForComparison(right);

        return normalizedLeft.Length > 0
            && normalizedRight.Length > 0
            && string.Equals(normalizedLeft, normalizedRight, StringComparison.Ordinal);
    }
}
