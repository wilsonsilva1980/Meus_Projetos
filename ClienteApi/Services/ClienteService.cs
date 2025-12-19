using ClienteApi.Data;
using ClienteApi.Models;
using ClienteApi.Models.DTOs;
using ClienteApi.Validators;
using Microsoft.EntityFrameworkCore;

namespace ClienteApi.Services;

/// <summary>
/// Service implementation for Cliente operations
/// </summary>
public class ClienteService : IClienteService
{
    private readonly AppDbContext _context;

    public ClienteService(AppDbContext context)
    {
        _context = context;
    }

    /// <inheritdoc/>
    public async Task<(IEnumerable<ClienteResponseDto> Items, int TotalCount)> GetAllAsync(int page = 1, int pageSize = 10, bool includeInactive = false)
    {
        var query = _context.Clientes.AsQueryable();

        if (!includeInactive)
        {
            query = query.Where(c => c.Ativo);
        }

        var totalCount = await query.CountAsync();

        var items = await query
            .OrderBy(c => c.Nome)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .Select(c => MapToResponseDto(c))
            .ToListAsync();

        return (items, totalCount);
    }

    /// <inheritdoc/>
    public async Task<ClienteResponseDto?> GetByIdAsync(int id)
    {
        var cliente = await _context.Clientes.FindAsync(id);
        return cliente == null ? null : MapToResponseDto(cliente);
    }

    /// <inheritdoc/>
    public async Task<ClienteResponseDto?> GetByCpfAsync(string cpf)
    {
        var normalizedCpf = CpfValidator.Unformat(cpf);
        var cliente = await _context.Clientes
            .FirstOrDefaultAsync(c => c.Cpf.Replace(".", "").Replace("-", "") == normalizedCpf);
        return cliente == null ? null : MapToResponseDto(cliente);
    }

    /// <inheritdoc/>
    public async Task<ClienteResponseDto?> GetByCodigoClienteAsync(string codigoCliente)
    {
        var cliente = await _context.Clientes
            .FirstOrDefaultAsync(c => c.CodigoCliente == codigoCliente);
        return cliente == null ? null : MapToResponseDto(cliente);
    }

    /// <inheritdoc/>
    public async Task<ClienteResponseDto> CreateAsync(ClienteCreateDto dto)
    {
        var cliente = new Cliente
        {
            Nome = dto.Nome.Trim(),
            Cpf = CpfValidator.Format(dto.Cpf),
            Rg = string.IsNullOrWhiteSpace(dto.Rg) ? null : RgValidator.Format(dto.Rg),
            CodigoCliente = dto.CodigoCliente.Trim().ToUpperInvariant(),
            Email = dto.Email.Trim().ToLowerInvariant(),
            DataCadastro = DateTime.UtcNow,
            Ativo = true
        };

        _context.Clientes.Add(cliente);
        await _context.SaveChangesAsync();

        return MapToResponseDto(cliente);
    }

    /// <inheritdoc/>
    public async Task<ClienteResponseDto?> UpdateAsync(int id, ClienteUpdateDto dto)
    {
        var cliente = await _context.Clientes.FindAsync(id);
        if (cliente == null)
            return null;

        cliente.Nome = dto.Nome.Trim();
        cliente.Cpf = CpfValidator.Format(dto.Cpf);
        cliente.Rg = string.IsNullOrWhiteSpace(dto.Rg) ? null : RgValidator.Format(dto.Rg);
        cliente.CodigoCliente = dto.CodigoCliente.Trim().ToUpperInvariant();
        cliente.Email = dto.Email.Trim().ToLowerInvariant();
        cliente.Ativo = dto.Ativo;
        cliente.DataAtualizacao = DateTime.UtcNow;

        await _context.SaveChangesAsync();

        return MapToResponseDto(cliente);
    }

    /// <inheritdoc/>
    public async Task<bool> DeleteAsync(int id)
    {
        var cliente = await _context.Clientes.FindAsync(id);
        if (cliente == null)
            return false;

        // Soft delete - just set Ativo to false
        cliente.Ativo = false;
        cliente.DataAtualizacao = DateTime.UtcNow;

        await _context.SaveChangesAsync();
        return true;
    }

    /// <inheritdoc/>
    public async Task<bool> CpfExistsAsync(string cpf, int? excludeId = null)
    {
        var normalizedCpf = CpfValidator.Format(cpf);
        var query = _context.Clientes.Where(c => c.Cpf == normalizedCpf);

        if (excludeId.HasValue)
        {
            query = query.Where(c => c.Id != excludeId.Value);
        }

        return await query.AnyAsync();
    }

    /// <inheritdoc/>
    public async Task<bool> EmailExistsAsync(string email, int? excludeId = null)
    {
        var normalizedEmail = email.Trim().ToLowerInvariant();
        var query = _context.Clientes.Where(c => c.Email == normalizedEmail);

        if (excludeId.HasValue)
        {
            query = query.Where(c => c.Id != excludeId.Value);
        }

        return await query.AnyAsync();
    }

    /// <inheritdoc/>
    public async Task<bool> CodigoClienteExistsAsync(string codigoCliente, int? excludeId = null)
    {
        var normalizedCodigo = codigoCliente.Trim().ToUpperInvariant();
        var query = _context.Clientes.Where(c => c.CodigoCliente == normalizedCodigo);

        if (excludeId.HasValue)
        {
            query = query.Where(c => c.Id != excludeId.Value);
        }

        return await query.AnyAsync();
    }

    /// <summary>
    /// Maps a Cliente entity to a ClienteResponseDto
    /// </summary>
    private static ClienteResponseDto MapToResponseDto(Cliente cliente)
    {
        return new ClienteResponseDto
        {
            Id = cliente.Id,
            Nome = cliente.Nome,
            Cpf = cliente.Cpf,
            Rg = cliente.Rg,
            CodigoCliente = cliente.CodigoCliente,
            Email = cliente.Email,
            DataCadastro = cliente.DataCadastro,
            DataAtualizacao = cliente.DataAtualizacao,
            Ativo = cliente.Ativo
        };
    }
}
