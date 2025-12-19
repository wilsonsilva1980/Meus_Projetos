using System.Text.RegularExpressions;

namespace ClienteApi.Validators;

/// <summary>
/// Validator for Brazilian CPF (Cadastro de Pessoas Físicas)
/// </summary>
public static class CpfValidator
{
    /// <summary>
    /// Validates a CPF number using the official algorithm
    /// </summary>
    /// <param name="cpf">CPF string to validate (with or without formatting)</param>
    /// <returns>True if the CPF is valid, false otherwise</returns>
    public static bool IsValid(string? cpf)
    {
        if (string.IsNullOrWhiteSpace(cpf))
            return false;

        // Remove non-numeric characters
        cpf = Regex.Replace(cpf, @"[^\d]", "");

        // CPF must have exactly 11 digits
        if (cpf.Length != 11)
            return false;

        // Check for known invalid CPFs (all same digits)
        if (cpf.Distinct().Count() == 1)
            return false;

        // Calculate first verification digit
        int sum = 0;
        for (int i = 0; i < 9; i++)
        {
            sum += int.Parse(cpf[i].ToString()) * (10 - i);
        }
        int remainder = sum % 11;
        int firstDigit = remainder < 2 ? 0 : 11 - remainder;

        if (int.Parse(cpf[9].ToString()) != firstDigit)
            return false;

        // Calculate second verification digit
        sum = 0;
        for (int i = 0; i < 10; i++)
        {
            sum += int.Parse(cpf[i].ToString()) * (11 - i);
        }
        remainder = sum % 11;
        int secondDigit = remainder < 2 ? 0 : 11 - remainder;

        if (int.Parse(cpf[10].ToString()) != secondDigit)
            return false;

        return true;
    }

    /// <summary>
    /// Formats a CPF string to the standard format (000.000.000-00)
    /// </summary>
    /// <param name="cpf">CPF string to format</param>
    /// <returns>Formatted CPF string or the original if invalid</returns>
    public static string Format(string? cpf)
    {
        if (string.IsNullOrWhiteSpace(cpf))
            return string.Empty;

        // Remove non-numeric characters
        cpf = Regex.Replace(cpf, @"[^\d]", "");

        if (cpf.Length != 11)
            return cpf;

        return $"{cpf.Substring(0, 3)}.{cpf.Substring(3, 3)}.{cpf.Substring(6, 3)}-{cpf.Substring(9, 2)}";
    }

    /// <summary>
    /// Removes formatting from a CPF string
    /// </summary>
    /// <param name="cpf">CPF string to unformat</param>
    /// <returns>Unformatted CPF string (digits only)</returns>
    public static string Unformat(string? cpf)
    {
        if (string.IsNullOrWhiteSpace(cpf))
            return string.Empty;

        return Regex.Replace(cpf, @"[^\d]", "");
    }
}
