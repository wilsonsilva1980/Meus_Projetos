using System.Text.RegularExpressions;

namespace ClienteApi.Validators;

/// <summary>
/// Validator for Brazilian RG (Registro Geral - General Registry)
/// </summary>
public static class RgValidator
{
    /// <summary>
    /// Validates an RG number format
    /// Note: RG validation is state-specific in Brazil and doesn't have a universal algorithm
    /// This validator checks for basic format compliance
    /// </summary>
    /// <param name="rg">RG string to validate (with or without formatting)</param>
    /// <returns>True if the RG format is valid, false otherwise</returns>
    public static bool IsValid(string? rg)
    {
        if (string.IsNullOrWhiteSpace(rg))
            return true; // RG is optional

        // Remove non-alphanumeric characters (RG can have X as last digit)
        string cleanRg = Regex.Replace(rg.ToUpper(), @"[^\dX]", "");

        // RG typically has 7-9 digits (last can be X)
        if (cleanRg.Length < 7 || cleanRg.Length > 9)
            return false;

        // Check if only the last character can be X
        string digitsOnly = cleanRg.Substring(0, cleanRg.Length - 1);
        if (!digitsOnly.All(char.IsDigit))
            return false;

        // Last character must be digit or X
        char lastChar = cleanRg[cleanRg.Length - 1];
        if (!char.IsDigit(lastChar) && lastChar != 'X')
            return false;

        return true;
    }

    /// <summary>
    /// Formats an RG string to a common format (00.000.000-0)
    /// Note: RG format varies by state; this uses a common format
    /// </summary>
    /// <param name="rg">RG string to format</param>
    /// <returns>Formatted RG string or the original if invalid/too short</returns>
    public static string Format(string? rg)
    {
        if (string.IsNullOrWhiteSpace(rg))
            return string.Empty;

        // Remove non-alphanumeric characters
        string cleanRg = Regex.Replace(rg.ToUpper(), @"[^\dX]", "");

        if (cleanRg.Length < 8)
            return rg;

        if (cleanRg.Length == 9)
        {
            return $"{cleanRg.Substring(0, 2)}.{cleanRg.Substring(2, 3)}.{cleanRg.Substring(5, 3)}-{cleanRg.Substring(8, 1)}";
        }
        else if (cleanRg.Length == 8)
        {
            return $"{cleanRg.Substring(0, 2)}.{cleanRg.Substring(2, 3)}.{cleanRg.Substring(5, 2)}-{cleanRg.Substring(7, 1)}";
        }

        return rg;
    }

    /// <summary>
    /// Removes formatting from an RG string
    /// </summary>
    /// <param name="rg">RG string to unformat</param>
    /// <returns>Unformatted RG string (alphanumeric only)</returns>
    public static string Unformat(string? rg)
    {
        if (string.IsNullOrWhiteSpace(rg))
            return string.Empty;

        return Regex.Replace(rg.ToUpper(), @"[^\dX]", "");
    }
}
