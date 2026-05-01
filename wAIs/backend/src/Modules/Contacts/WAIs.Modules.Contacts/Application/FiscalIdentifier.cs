using System.Text.RegularExpressions;

namespace WAIs.Modules.Contacts.Application;

/// <summary>
/// Validates Argentine CUIT/CUIL identifiers. Accepts plain (11 digits) or
/// dashed (XX-XXXXXXXX-X) input. Verifies the modulo-11 check digit.
/// </summary>
internal static partial class FiscalIdentifier
{
    private static readonly int[] Multipliers = [5, 4, 3, 2, 7, 6, 5, 4, 3, 2];

    [GeneratedRegex("[^0-9]")]
    private static partial Regex NonDigit();

    /// <summary>Returns the canonical 11-digit form, or null if invalid.</summary>
    public static string? Normalize(string? value)
    {
        if (string.IsNullOrWhiteSpace(value))
        {
            return null;
        }
        string digits = NonDigit().Replace(value, string.Empty);
        return digits.Length == 11 && IsValidCuit(digits) ? digits : null;
    }

    /// <summary>True when the supplied CUIT/CUIL is structurally valid.</summary>
    public static bool IsValid(string? value) => Normalize(value) is not null;

    private static bool IsValidCuit(string digits)
    {
        int sum = 0;
        for (int i = 0; i < 10; i++)
        {
            sum += (digits[i] - '0') * Multipliers[i];
        }
        int remainder = sum % 11;
        int check = remainder == 0 ? 0 : 11 - remainder;
        if (check == 11)
        {
            check = 0;
        }
        return check < 10 && digits[10] - '0' == check;
    }
}
