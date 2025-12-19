using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ClienteApi.Models;

/// <summary>
/// Represents a customer entity in the system
/// </summary>
[Table("Clientes")]
public class Cliente
{
    /// <summary>
    /// Unique identifier for the customer
    /// </summary>
    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    public int Id { get; set; }

    /// <summary>
    /// Customer's full name
    /// </summary>
    [Required(ErrorMessage = "Nome is required")]
    [MaxLength(100, ErrorMessage = "Nome cannot exceed 100 characters")]
    public string Nome { get; set; } = string.Empty;

    /// <summary>
    /// Customer's CPF (Brazilian individual taxpayer registry)
    /// Format: 000.000.000-00
    /// </summary>
    [Required(ErrorMessage = "CPF is required")]
    [MaxLength(14, ErrorMessage = "CPF cannot exceed 14 characters")]
    public string Cpf { get; set; } = string.Empty;

    /// <summary>
    /// Customer's RG (Brazilian identity card number)
    /// Format: 00.000.000-0
    /// </summary>
    [MaxLength(12, ErrorMessage = "RG cannot exceed 12 characters")]
    public string? Rg { get; set; }

    /// <summary>
    /// Unique customer code for internal reference
    /// </summary>
    [Required(ErrorMessage = "CodigoCliente is required")]
    [MaxLength(20, ErrorMessage = "CodigoCliente cannot exceed 20 characters")]
    public string CodigoCliente { get; set; } = string.Empty;

    /// <summary>
    /// Customer's email address
    /// </summary>
    [Required(ErrorMessage = "Email is required")]
    [MaxLength(150, ErrorMessage = "Email cannot exceed 150 characters")]
    [EmailAddress(ErrorMessage = "Invalid email format")]
    public string Email { get; set; } = string.Empty;

    /// <summary>
    /// Date when the customer was registered
    /// </summary>
    public DateTime DataCadastro { get; set; } = DateTime.UtcNow;

    /// <summary>
    /// Date of the last update to the customer record
    /// </summary>
    public DateTime? DataAtualizacao { get; set; }

    /// <summary>
    /// Indicates whether the customer is active
    /// </summary>
    public bool Ativo { get; set; } = true;
}
