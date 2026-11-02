using System.Text.RegularExpressions;

namespace Ordinace.Application.Validators;

public static class InsuranceIdValidator
{
    private static readonly Regex CleanRegex = new(@"[^\d]", RegexOptions.Compiled);

    /// <summary>
    /// Normalizes insurance ID by stripping slashes, spaces and other non-digits.
    /// </summary>
    public static string Normalize(string insuranceId)
    {
        if (string.IsNullOrWhiteSpace(insuranceId))
            return string.Empty;

        return CleanRegex.Replace(insuranceId, "");
    }

    /// <summary>
    /// Validates format of Czech rodné číslo / insurance ID.
    /// </summary>
    public static bool IsValid(string insuranceId)
    {
        var cleaned = Normalize(insuranceId);
        if (cleaned.Length != 9 && cleaned.Length != 10)
        {
            return false;
        }

        if (!long.TryParse(cleaned, out var number))
        {
            return false;
        }

        if (cleaned.Length == 10)
        {
            var firstNine = long.Parse(cleaned[..9]);
            var checkDigit = int.Parse(cleaned[9..10]);
            var mod = firstNine % 11;
            if (mod == 10)
                mod = 0;

            if (mod != checkDigit)
            {
                return false;
            }
        }

        return true;
    }
}
