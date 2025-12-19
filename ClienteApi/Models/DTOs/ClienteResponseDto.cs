namespace ClienteApi.Models.DTOs;

/// <summary>
/// Data Transfer Object for customer response
/// </summary>
public class ClienteResponseDto
{
    /// <summary>
    /// Unique identifier for the customer
    /// </summary>
    /// <example>1</example>
    public int Id { get; set; }

    /// <summary>
    /// Customer's full name
    /// </summary>
    /// <example>João da Silva</example>
    public string Nome { get; set; } = string.Empty;

    /// <summary>
    /// Customer's CPF (Brazilian individual taxpayer registry)
    /// </summary>
    /// <example>123.456.789-09</example>
    public string Cpf { get; set; } = string.Empty;

    /// <summary>
    /// Customer's RG (Brazilian identity card number)
    /// </summary>
    /// <example>12.345.678-9</example>
    public string? Rg { get; set; }

    /// <summary>
    /// Unique customer code for internal reference
    /// </summary>
    /// <example>CLI001</example>
    public string CodigoCliente { get; set; } = string.Empty;

    /// <summary>
    /// Customer's email address
    /// </summary>
    /// <example>joao.silva@email.com</example>
    public string Email { get; set; } = string.Empty;

    /// <summary>
    /// Date when the customer was registered
    /// </summary>
    /// <example>2025-12-19T16:00:00Z</example>
    public DateTime DataCadastro { get; set; }

    /// <summary>
    /// Date of the last update to the customer record
    /// </summary>
    /// <example>2025-12-19T17:30:00Z</example>
    public DateTime? DataAtualizacao { get; set; }

    /// <summary>
    /// Indicates whether the customer is active
    /// </summary>
    /// <example>true</example>
    public bool Ativo { get; set; }
}
