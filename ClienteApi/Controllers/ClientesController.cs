using ClienteApi.Models.DTOs;
using ClienteApi.Services;
using Microsoft.AspNetCore.Mvc;

namespace ClienteApi.Controllers;

/// <summary>
/// Controller for managing customer (Cliente) operations
/// </summary>
[ApiController]
[Route("api/[controller]")]
[Produces("application/json")]
public class ClientesController : ControllerBase
{
    private readonly IClienteService _clienteService;
    private readonly ILogger<ClientesController> _logger;

    public ClientesController(IClienteService clienteService, ILogger<ClientesController> logger)
    {
        _clienteService = clienteService;
        _logger = logger;
    }

    /// <summary>
    /// Gets all customers with pagination
    /// </summary>
    /// <param name="page">Page number (default: 1)</param>
    /// <param name="pageSize">Number of items per page (default: 10, max: 100)</param>
    /// <param name="includeInactive">Whether to include inactive customers (default: false)</param>
    /// <returns>Paginated list of customers</returns>
    /// <response code="200">Returns the list of customers</response>
    [HttpGet]
    [ProducesResponseType(typeof(PaginatedResponse<ClienteResponseDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<PaginatedResponse<ClienteResponseDto>>> GetAll(
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 10,
        [FromQuery] bool includeInactive = false)
    {
        if (page < 1) page = 1;
        if (pageSize < 1) pageSize = 10;
        if (pageSize > 100) pageSize = 100;

        var (items, totalCount) = await _clienteService.GetAllAsync(page, pageSize, includeInactive);

        var response = new PaginatedResponse<ClienteResponseDto>
        {
            Items = items,
            Page = page,
            PageSize = pageSize,
            TotalCount = totalCount,
            TotalPages = (int)Math.Ceiling((double)totalCount / pageSize)
        };

        return Ok(response);
    }

    /// <summary>
    /// Gets a customer by ID
    /// </summary>
    /// <param name="id">Customer ID</param>
    /// <returns>Customer data</returns>
    /// <response code="200">Returns the customer</response>
    /// <response code="404">Customer not found</response>
    [HttpGet("{id:int}")]
    [ProducesResponseType(typeof(ClienteResponseDto), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ClienteResponseDto>> GetById(int id)
    {
        var cliente = await _clienteService.GetByIdAsync(id);
        if (cliente == null)
        {
            return NotFound(new ErrorResponse { Message = $"Customer with ID {id} not found" });
        }

        return Ok(cliente);
    }

    /// <summary>
    /// Gets a customer by CPF
    /// </summary>
    /// <param name="cpf">Customer CPF</param>
    /// <returns>Customer data</returns>
    /// <response code="200">Returns the customer</response>
    /// <response code="404">Customer not found</response>
    [HttpGet("cpf/{cpf}")]
    [ProducesResponseType(typeof(ClienteResponseDto), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ClienteResponseDto>> GetByCpf(string cpf)
    {
        var cliente = await _clienteService.GetByCpfAsync(cpf);
        if (cliente == null)
        {
            return NotFound(new ErrorResponse { Message = $"Customer with CPF {cpf} not found" });
        }

        return Ok(cliente);
    }

    /// <summary>
    /// Gets a customer by customer code
    /// </summary>
    /// <param name="codigo">Customer code</param>
    /// <returns>Customer data</returns>
    /// <response code="200">Returns the customer</response>
    /// <response code="404">Customer not found</response>
    [HttpGet("codigo/{codigo}")]
    [ProducesResponseType(typeof(ClienteResponseDto), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ClienteResponseDto>> GetByCodigoCliente(string codigo)
    {
        var cliente = await _clienteService.GetByCodigoClienteAsync(codigo);
        if (cliente == null)
        {
            return NotFound(new ErrorResponse { Message = $"Customer with code {codigo} not found" });
        }

        return Ok(cliente);
    }

    /// <summary>
    /// Creates a new customer
    /// </summary>
    /// <param name="dto">Customer creation data</param>
    /// <returns>Created customer data</returns>
    /// <response code="201">Customer created successfully</response>
    /// <response code="400">Validation error</response>
    /// <response code="409">CPF, email, or customer code already exists</response>
    [HttpPost]
    [ProducesResponseType(typeof(ClienteResponseDto), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status409Conflict)]
    public async Task<ActionResult<ClienteResponseDto>> Create([FromBody] ClienteCreateDto dto)
    {
        // Check for duplicate CPF
        if (await _clienteService.CpfExistsAsync(dto.Cpf))
        {
            return Conflict(new ErrorResponse { Message = "A customer with this CPF already exists" });
        }

        // Check for duplicate email
        if (await _clienteService.EmailExistsAsync(dto.Email))
        {
            return Conflict(new ErrorResponse { Message = "A customer with this email already exists" });
        }

        // Check for duplicate customer code
        if (await _clienteService.CodigoClienteExistsAsync(dto.CodigoCliente))
        {
            return Conflict(new ErrorResponse { Message = "A customer with this code already exists" });
        }

        var cliente = await _clienteService.CreateAsync(dto);
        _logger.LogInformation("Customer created with ID {Id}", cliente.Id);

        return CreatedAtAction(nameof(GetById), new { id = cliente.Id }, cliente);
    }

    /// <summary>
    /// Updates an existing customer
    /// </summary>
    /// <param name="id">Customer ID</param>
    /// <param name="dto">Customer update data</param>
    /// <returns>Updated customer data</returns>
    /// <response code="200">Customer updated successfully</response>
    /// <response code="400">Validation error</response>
    /// <response code="404">Customer not found</response>
    /// <response code="409">CPF, email, or customer code already exists</response>
    [HttpPut("{id:int}")]
    [ProducesResponseType(typeof(ClienteResponseDto), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status409Conflict)]
    public async Task<ActionResult<ClienteResponseDto>> Update(int id, [FromBody] ClienteUpdateDto dto)
    {
        // Check if customer exists
        var existingCliente = await _clienteService.GetByIdAsync(id);
        if (existingCliente == null)
        {
            return NotFound(new ErrorResponse { Message = $"Customer with ID {id} not found" });
        }

        // Check for duplicate CPF
        if (await _clienteService.CpfExistsAsync(dto.Cpf, id))
        {
            return Conflict(new ErrorResponse { Message = "A customer with this CPF already exists" });
        }

        // Check for duplicate email
        if (await _clienteService.EmailExistsAsync(dto.Email, id))
        {
            return Conflict(new ErrorResponse { Message = "A customer with this email already exists" });
        }

        // Check for duplicate customer code
        if (await _clienteService.CodigoClienteExistsAsync(dto.CodigoCliente, id))
        {
            return Conflict(new ErrorResponse { Message = "A customer with this code already exists" });
        }

        var cliente = await _clienteService.UpdateAsync(id, dto);
        _logger.LogInformation("Customer updated with ID {Id}", id);

        return Ok(cliente);
    }

    /// <summary>
    /// Deletes a customer (soft delete)
    /// </summary>
    /// <param name="id">Customer ID</param>
    /// <returns>No content</returns>
    /// <response code="204">Customer deleted successfully</response>
    /// <response code="404">Customer not found</response>
    [HttpDelete("{id:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Delete(int id)
    {
        var result = await _clienteService.DeleteAsync(id);
        if (!result)
        {
            return NotFound(new ErrorResponse { Message = $"Customer with ID {id} not found" });
        }

        _logger.LogInformation("Customer soft-deleted with ID {Id}", id);
        return NoContent();
    }
}

/// <summary>
/// Paginated response wrapper
/// </summary>
/// <typeparam name="T">Type of items in the response</typeparam>
public class PaginatedResponse<T>
{
    /// <summary>
    /// List of items
    /// </summary>
    public IEnumerable<T> Items { get; set; } = Enumerable.Empty<T>();

    /// <summary>
    /// Current page number
    /// </summary>
    public int Page { get; set; }

    /// <summary>
    /// Number of items per page
    /// </summary>
    public int PageSize { get; set; }

    /// <summary>
    /// Total number of items
    /// </summary>
    public int TotalCount { get; set; }

    /// <summary>
    /// Total number of pages
    /// </summary>
    public int TotalPages { get; set; }
}

/// <summary>
/// Error response model
/// </summary>
public class ErrorResponse
{
    /// <summary>
    /// Error message
    /// </summary>
    public string Message { get; set; } = string.Empty;
}
