# Cliente API

A RESTful API for customer (Cliente) registration built with .NET 9, Entity Framework Core, and Swagger documentation.

## Features

- Full CRUD operations for customer management
- CPF and RG validation (Brazilian documents)
- Email validation
- Swagger/OpenAPI documentation
- SQL Server database with Entity Framework Core
- FluentValidation for input validation
- Soft delete functionality
- Pagination support

## Technology Stack

- **.NET 9** - Web API Framework
- **Entity Framework Core 9** - ORM
- **SQL Server** - Database
- **Swashbuckle** - Swagger/OpenAPI documentation
- **FluentValidation** - Input validation

## Project Structure

```
ClienteApi/
├── Controllers/
│   └── ClientesController.cs       # API endpoints
├── Data/
│   └── AppDbContext.cs             # EF Core database context
├── Models/
│   ├── Cliente.cs                  # Customer entity
│   └── DTOs/
│       ├── ClienteCreateDto.cs     # Create request DTO
│       ├── ClienteUpdateDto.cs     # Update request DTO
│       └── ClienteResponseDto.cs   # Response DTO
├── Services/
│   ├── IClienteService.cs          # Service interface
│   └── ClienteService.cs           # Service implementation
├── Validators/
│   ├── CpfValidator.cs             # CPF validation logic
│   ├── RgValidator.cs              # RG validation logic
│   ├── ClienteCreateValidator.cs   # Create DTO validator
│   └── ClienteUpdateValidator.cs   # Update DTO validator
├── Properties/
│   └── launchSettings.json         # Launch configuration
├── appsettings.json                # Application configuration
├── appsettings.Development.json    # Development configuration
├── Program.cs                      # Application entry point
└── ClienteApi.csproj               # Project file
```

## Getting Started

### Prerequisites

- .NET 9 SDK
- SQL Server (local or remote)

### Configuration

1. Update the connection string in `appsettings.json`:

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=localhost;Database=ClienteDb;Trusted_Connection=True;TrustServerCertificate=True;"
  }
}
```

### Running the Application

```bash
# Restore packages
dotnet restore

# Run the application
dotnet run

# Or run with watch for development
dotnet watch run
```

The API will be available at:
- HTTP: http://localhost:5000
- HTTPS: https://localhost:5001
- Swagger UI: http://localhost:5000/swagger

### Database Migrations

```bash
# Create a new migration
dotnet ef migrations add InitialCreate

# Apply migrations
dotnet ef database update
```

## API Endpoints

| Method | Endpoint | Description |
|--------|----------|-------------|
| GET | `/api/clientes` | List all customers (paginated) |
| GET | `/api/clientes/{id}` | Get customer by ID |
| GET | `/api/clientes/cpf/{cpf}` | Get customer by CPF |
| GET | `/api/clientes/codigo/{codigo}` | Get customer by code |
| POST | `/api/clientes` | Create new customer |
| PUT | `/api/clientes/{id}` | Update customer |
| DELETE | `/api/clientes/{id}` | Delete customer (soft delete) |
| GET | `/health` | Health check endpoint |

## Request/Response Examples

### Create Customer (POST /api/clientes)

**Request:**
```json
{
  "nome": "João da Silva",
  "cpf": "123.456.789-09",
  "rg": "12.345.678-9",
  "codigoCliente": "CLI001",
  "email": "joao.silva@email.com"
}
```

**Response (201 Created):**
```json
{
  "id": 1,
  "nome": "João da Silva",
  "cpf": "123.456.789-09",
  "rg": "12.345.678-9",
  "codigoCliente": "CLI001",
  "email": "joao.silva@email.com",
  "dataCadastro": "2025-12-19T16:00:00Z",
  "dataAtualizacao": null,
  "ativo": true
}
```

### List Customers (GET /api/clientes)

**Query Parameters:**
- `page` (int): Page number (default: 1)
- `pageSize` (int): Items per page (default: 10, max: 100)
- `includeInactive` (bool): Include inactive customers (default: false)

**Response:**
```json
{
  "items": [...],
  "page": 1,
  "pageSize": 10,
  "totalCount": 50,
  "totalPages": 5
}
```

## Validation Rules

### CPF
- Required field
- Must be a valid Brazilian CPF (algorithm validation)
- Format: `000.000.000-00` or `00000000000`
- Must be unique

### RG
- Optional field
- Format: `00.000.000-0` or `000000000`
- 7-9 characters (last can be X)

### Email
- Required field
- Must be a valid email format
- Maximum 150 characters
- Must be unique

### CodigoCliente
- Required field
- Alphanumeric characters only
- Maximum 20 characters
- Must be unique

## Error Responses

| Status Code | Description |
|-------------|-------------|
| 200 | Success |
| 201 | Created successfully |
| 204 | Deleted successfully |
| 400 | Validation error |
| 404 | Resource not found |
| 409 | Conflict (duplicate CPF, email, or code) |
| 500 | Internal server error |

## License

MIT License
