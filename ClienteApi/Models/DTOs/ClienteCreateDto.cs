using System.ComponentModel.DataAnnotations;

namespace ClienteApi.Models.DTOs;

/// <summary>
/// Data Transfer Object for creating a new customer
/// </summary>
public class ClienteCreateDto
{
    /// <summary>
    /// Customer's full name (required, max 100 characters)
    /// </summary>
    /// <example>João da Silva</example>
    [Required(ErrorMessage = "Nome is required")]
    [MaxLength(100, ErrorMessage = "Nome cannot exceed 100 characters")]
    public string Nome { get; set; } = string.Empty;

    /// <summary>
    /// Customer's CPF (required, format: 000.000.000-00 or 00000000000)
    /// </summary>
    /// <example>123.456.789-09</example>
    [Required(ErrorMessage = "CPF is required")]
    public string Cpf { get; set; } = string.Empty;

    /// <summary>
    /// Customer's RG (optional, format: 00.000.000-0 or 000000000)
    /// </summary>
    /// <example>12.345.678-9</example>
    public string? Rg { get; set; }

    /// <summary>
    /// Unique customer code (required, max 20 characters)
    /// </summary>
    /// <example>CLI001</example>
    [Required(ErrorMessage = "CodigoCliente is required")]
    [MaxLength(20, ErrorMessage = "CodigoCliente cannot exceed 20 characters")]
    public string CodigoCliente { get; set; } = string.Empty;

    /// <summary>
    /// Customer's email address (required, max 150 characters)
    /// </summary>
    /// <example>joao.silva@email.com</example>
    [Required(ErrorMessage = "Email is required")]
    [MaxLength(150, ErrorMessage = "Email cannot exceed 150 characters")]
    [EmailAddress(ErrorMessage = "Invalid email format")]
    public string Email { get; set; } = string.Empty;
}
