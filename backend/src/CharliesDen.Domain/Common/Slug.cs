using System.Globalization;
using System.Text;

namespace CharliesDen.Domain.Common;

/// <summary>
/// Builds URL-friendly identifiers, e.g.
/// <c>Bucephalandra 'Brownie Blue'</c> becomes <c>bucephalandra-brownie-blue</c>.
/// </summary>
public static class Slug
{
    public static string From(string value)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(value);

        // Split accented characters into base letter + accent mark, then drop the marks (é -> e).
        var normalized = value.Normalize(NormalizationForm.FormD);
        var builder = new StringBuilder(normalized.Length);

        foreach (var character in normalized)
        {
            if (CharUnicodeInfo.GetUnicodeCategory(character) == UnicodeCategory.NonSpacingMark)
            {
                continue;
            }

            if (char.IsAsciiLetterOrDigit(character))
            {
                builder.Append(char.ToLowerInvariant(character));
            }
            else if (builder.Length > 0 && builder[^1] != '-')
            {
                // Any run of spaces/punctuation collapses into a single dash.
                builder.Append('-');
            }
        }

        return builder.ToString().Trim('-');
    }
}
