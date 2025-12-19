using ClienteApi.Models.DTOs;

namespace ClienteApi.Services;

/// <summary>
/// Interface for Cliente service operations
/// </summary>
public interface IClienteService
{
    /// <summary>
    /// Gets all active customers with pagination
    /// </summary>
    /// <param name="page">Page number (1-based)</param>
    /// <param name="pageSize">Number of items per page</param>
    /// <param name="includeInactive">Whether to include inactive customers</param>
    /// <returns>Paginated list of customers</returns>
    Task<(IEnumerable<ClienteResponseDto> Items, int TotalCount)> GetAllAsync(int page = 1, int pageSize = 10, bool includeInactive = false);

    /// <summary>
    /// Gets a customer by their ID
    /// </summary>
    /// <param name="id">Customer ID</param>
    /// <returns>Customer data or null if not found</returns>
    Task<ClienteResponseDto?> GetByIdAsync(int id);

    /// <summary>
    /// Gets a customer by their CPF
    /// </summary>
    /// <param name="cpf">Customer CPF</param>
    /// <returns>Customer data or null if not found</returns>
    Task<ClienteResponseDto?> GetByCpfAsync(string cpf);

    /// <summary>
    /// Gets a customer by their customer code
    /// </summary>
    /// <param name="codigoCliente">Customer code</param>
    /// <returns>Customer data or null if not found</returns>
    Task<ClienteResponseDto?> GetByCodigoClienteAsync(string codigoCliente);

    /// <summary>
    /// Creates a new customer
    /// </summary>
    /// <param name="dto">Customer creation data</param>
    /// <returns>Created customer data</returns>
    Task<ClienteResponseDto> CreateAsync(ClienteCreateDto dto);

    /// <summary>
    /// Updates an existing customer
    /// </summary>
    /// <param name="id">Customer ID</param>
    /// <param name="dto">Customer update data</param>
    /// <returns>Updated customer data or null if not found</returns>
    Task<ClienteResponseDto?> UpdateAsync(int id, ClienteUpdateDto dto);

    /// <summary>
    /// Soft deletes a customer (sets Ativo to false)
    /// </summary>
    /// <param name="id">Customer ID</param>
    /// <returns>True if deleted, false if not found</returns>
    Task<bool> DeleteAsync(int id);

    /// <summary>
    /// Checks if a CPF already exists for another customer
    /// </summary>
    /// <param name="cpf">CPF to check</param>
    /// <param name="excludeId">Customer ID to exclude from check (for updates)</param>
    /// <returns>True if CPF exists, false otherwise</returns>
    Task<bool> CpfExistsAsync(string cpf, int? excludeId = null);

    /// <summary>
    /// Checks if an email already exists for another customer
    /// </summary>
    /// <param name="email">Email to check</param>
    /// <param name="excludeId">Customer ID to exclude from check (for updates)</param>
    /// <returns>True if email exists, false otherwise</returns>
    Task<bool> EmailExistsAsync(string email, int? excludeId = null);

    /// <summary>
    /// Checks if a customer code already exists for another customer
    /// </summary>
    /// <param name="codigoCliente">Customer code to check</param>
    /// <param name="excludeId">Customer ID to exclude from check (for updates)</param>
    /// <returns>True if code exists, false otherwise</returns>
    Task<bool> CodigoClienteExistsAsync(string codigoCliente, int? excludeId = null);
}
