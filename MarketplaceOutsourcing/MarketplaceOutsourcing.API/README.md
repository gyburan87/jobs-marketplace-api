# Marketplace Outsourcing Platform - API

A high-performance RESTful API for managing marketplace outsourcing jobs between customers and contractors. Built with ASP.NET Core, Entity Framework Core, and SQLite, with LRU caching for optimal performance at scale.

## Features

- **Customer Management**: Create, search, and manage customers with efficient indexed searches
- **Contractor Management**: Manage contractors with ratings and efficient search capabilities
- **Job Management**: Post jobs with budget, timeline, and detailed descriptions
- **Job Offers**: Contractors can bid on jobs with custom pricing
- **Acceptance Management**: Customers can accept job offers from contractors
- **LRU Caching**: Least Recently Used cache for hot data (customers and contractors) with O(1) operations
- **Input Validation**: Comprehensive validation at API and business logic layers
- **SOLID Principles**: Repository pattern, dependency injection, service abstraction
- **Scalability**: Designed to handle 100k+ contractors and 10M+ customers with concurrent requests

## Architecture

### 2-Tier Architecture

```
┌─────────────────────────────────────────────┐
│      REST API Layer (ASP.NET Core)          │
│  - Controllers for CRUD operations          │
│  - Input validation & error handling        │
├─────────────────────────────────────────────┤
│   Business Logic Layer (Services)           │
│  - Business rules enforcement               │
│  - Entity mapping (Models → DTOs)           │
│  - Service interfaces for abstraction       │
├─────────────────────────────────────────────┤
│  Repository & Caching Layer                 │
│  - LRU Cache (O(1) get/put/remove)          │
│  - Repository pattern abstraction           │
│  - Data access logic                        │
├─────────────────────────────────────────────┤
│  Persistence Layer (SQLite)                 │
│  - Entity Framework Core ORM                │
│  - Database migrations                      │
│  - Indexed queries for efficiency           │
└─────────────────────────────────────────────┘
```

## Quick Start

### Prerequisites
- .NET 10.0 SDK or later
- Git

### Installation

```bash
# Clone the repository
git clone https://github.com/gc185049/amcs-jobs-marketplace-api.git
cd MarketplaceOutsourcing

# Restore dependencies
dotnet restore

# Run the application
dotnet run --project MarketplaceOutsourcing.API
```

The API will start on `https://localhost:7069`

### Run Tests

```bash
dotnet test
```

## API Endpoints

### Customers

```
GET    /api/customers              - Get all customers
GET    /api/customers/{id}         - Get customer by ID
GET    /api/customers/search/{lastNamePart}  - Search customers by last name
POST   /api/customers              - Create new customer
PUT    /api/customers/{id}         - Update customer
DELETE /api/customers/{id}         - Delete customer
```

**Example Search**
```bash
curl "https://localhost:7069/api/customers/search/smi"
# Returns customers with last name containing "smi" (case-insensitive)
```

### Contractors

```
GET    /api/contractors            - Get all contractors
GET    /api/contractors/{id}       - Get contractor by ID
GET    /api/contractors/search/{namePart}    - Search contractors by name
POST   /api/contractors            - Create new contractor
PUT    /api/contractors/{id}       - Update contractor
DELETE /api/contractors/{id}       - Delete contractor
```

### Jobs

```
GET    /api/jobs                   - Get all jobs
GET    /api/jobs/{id}              - Get job by ID
GET    /api/jobs/customer/{customerId}      - Get jobs posted by a customer
GET    /api/jobs/available         - Get available jobs (not accepted)
POST   /api/jobs                   - Create new job
PUT    /api/jobs/{id}              - Update job (only if not accepted)
DELETE /api/jobs/{id}              - Delete job (only if not accepted)
POST   /api/jobs/{jobId}/accept-offer/{jobOfferId}  - Accept a job offer
```

### Job Offers

```
GET    /api/joboffers              - Get all job offers
GET    /api/joboffers/{id}         - Get job offer by ID
GET    /api/joboffers/job/{jobId}  - Get all offers for a job
GET    /api/joboffers/contractor/{contractorId}  - Get offers by contractor
POST   /api/joboffers              - Create new job offer
DELETE /api/joboffers/{id}         - Delete job offer
```

## Usage Examples

### 1. Create a Customer

```bash
curl -X POST "https://localhost:7069/api/customers" \
  -H "Content-Type: application/json" \
  -d '{"firstName": "John", "lastName": "Smith"}'
```

### 2. Create a Contractor

```bash
curl -X POST "https://localhost:7069/api/contractors" \
  -H "Content-Type: application/json" \
  -d '{"name": "Tech Solutions Inc", "rating": 4.8}'
```

### 3. Create a Job

```bash
curl -X POST "https://localhost:7069/api/jobs" \
  -H "Content-Type: application/json" \
  -d '{
	"customerId": 1,
	"startDate": "2026-07-01T00:00:00Z",
	"dueDate": "2026-07-15T00:00:00Z",
	"budget": 5000,
	"description": "Build responsive website"
  }'
```

### 4. Create a Job Offer

```bash
curl -X POST "https://localhost:7069/api/joboffers" \
  -H "Content-Type: application/json" \
  -d '{"jobId": 1, "contractorId": 1, "price": 4500}'
```

### 5. Accept a Job Offer

```bash
curl -X POST "https://localhost:7069/api/jobs/1/accept-offer/1"
```

### 6. Search Customers by Last Name

```bash
curl "https://localhost:7069/api/customers/search/smith"
```

## Key Features

### LRU Cache
- **O(1) Operations**: Get, put, and remove all execute in constant time
- **Capacity**: 10,000 customers + 100,000 contractors
- **Decorator Pattern**: Transparent caching without code changes
- **Eviction**: Least recently used items automatically evicted

### Input Validation
- **Customer**: FirstName & LastName (required, max 100 chars)
- **Contractor**: Name (required, max 150 chars), Rating (0-5)
- **Job**: CustomerId, StartDate, DueDate (after start), Budget (positive), Description (max 2000 chars)
- **JobOffer**: JobId, ContractorId, Price (positive), no duplicates

### Database Indices
- Customer.LastName - for efficient search queries
- Contractor.Name - for efficient search queries
- Job.CustomerId - for filtering by customer
- JobOffer (JobId, ContractorId) - unique constraint

### SOLID Principles
- **Single Responsibility**: Each class has one reason to change
- **Open/Closed**: Extensible through interfaces and services
- **Liskov Substitution**: Repository implementations interchangeable
- **Interface Segregation**: Focused, cohesive interfaces
- **Dependency Inversion**: Depend on abstractions, not implementations

## Project Structure

```
MarketplaceOutsourcing/
├── MarketplaceOutsourcing.Core/
│   ├── Models/              (Customer, Contractor, Job, JobOffer)
│   ├── DTOs/                (Data transfer objects)
│   ├── Interfaces/          (Repository interfaces)
│   └── Services/            (Service interfaces)
├── MarketplaceOutsourcing.Data/
│   ├── Repositories/        (Repository implementations + cached decorators)
│   ├── Services/            (Service implementations)
│   ├── Caching/             (LRU cache implementation)
│   └── MarketplaceDbContext.cs
├── MarketplaceOutsourcing.API/
│   ├── Controllers/         (REST endpoints)
│   ├── Program.cs           (DI configuration)
│   └── appsettings.json
└── MarketplaceOutsourcing.Tests/
	├── Services/            (Service unit tests)
	└── Models/              (Model validation tests)
```

## Database

SQLite database automatically created on first run with seed data:
- 4 sample customers
- 4 sample contractors
- All tables with indices and constraints

## Performance at Scale

Designed for 100k contractors and 10M+ customers:

1. **LRU Caching**: Hot data (customers, contractors) cached in memory with O(1) access
2. **Database Indices**: Strategic indices on search/filter columns
3. **Async/Await**: All I/O operations are non-blocking
4. **Connection Pooling**: Automatic via EF Core
5. **Scalability Path**: Easy migration to PostgreSQL for production

## Testing

Comprehensive unit tests with Moq:

```bash
# Run all tests
dotnet test

# Run specific test class
dotnet test --filter ClassName=CustomerServiceTests
```

Test coverage includes:
- Service layer business logic
- Model validation rules
- Repository operations
- DTO mapping

## Error Handling

API returns meaningful HTTP status codes:
- `200 OK` - Successful GET/PUT
- `201 Created` - Successful POST
- `204 No Content` - Successful DELETE
- `400 Bad Request` - Validation errors
- `404 Not Found` - Resource not found
- `500 Internal Server Error` - Server errors

## Future Enhancements

- Pagination for large result sets
- Advanced filtering and sorting
- Authentication & Authorization (JWT)
- Rate limiting
- GraphQL endpoint
- Real-time notifications (SignalR)
- PostgreSQL support for production
- Redis distributed caching
- Docker containerization
- Comprehensive Swagger/OpenAPI documentation

## Troubleshooting

**Database locked error**: Ensure only one instance is running

**Port already in use**: Change port in appsettings.json or run with:
```bash
dotnet run --urls "https://localhost:7070"
```

## License

MIT License - see LICENSE file for details

## Support

GitHub Issues: [Report issues](https://github.com/gc185049/amcs-jobs-marketplace-api/issues)

---

**Built with**: ASP.NET Core 10.0 | Entity Framework Core | SQLite | C# 13
