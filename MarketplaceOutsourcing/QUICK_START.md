# Quick Start Guide - Marketplace Outsourcing Platform

## 1. Build the Solution

```bash
cd M:\EBEB FILES\Visual Studio 2026\AMCS Code\MarketplaceOutsourcing
dotnet build
```

**Expected Output**: `Build succeeded with 6 warning(s) in X.Xs`

## 2. Run All Tests

```bash
dotnet test
```

**Expected Output**: `Test summary: total: 25, failed: 0, succeeded: 25, skipped: 0`

## 3. Start the API

```bash
dotnet run --project MarketplaceOutsourcing.API
```

**Expected Output**:
```
info: Microsoft.Hosting.Lifetime[14]
	  Now listening on: https://localhost:7069
	  Now listening on: http://localhost:5066
```

## 4. Test the Endpoints

### Option A: Using PowerShell

```powershell
# Get all customers
$customers = Invoke-RestMethod -Uri "https://localhost:7069/api/customers" -SkipCertificateCheck
Write-Output $customers | Format-Table

# Search customers
$result = Invoke-RestMethod -Uri "https://localhost:7069/api/customers/search/smith" -SkipCertificateCheck
Write-Output $result | Format-Table

# Get all contractors
$contractors = Invoke-RestMethod -Uri "https://localhost:7069/api/contractors" -SkipCertificateCheck
Write-Output $contractors | Format-Table

# Get available jobs
$jobs = Invoke-RestMethod -Uri "https://localhost:7069/api/jobs/available" -SkipCertificateCheck
Write-Output $jobs | Format-Table
```

### Option B: Using curl

```bash
# Get all customers
curl -k "https://localhost:7069/api/customers"

# Search customers by last name
curl -k "https://localhost:7069/api/customers/search/smith"

# Get all contractors
curl -k "https://localhost:7069/api/contractors"

# Search contractors by name
curl -k "https://localhost:7069/api/contractors/search/tech"

# Get available jobs
curl -k "https://localhost:7069/api/jobs/available"
```

### Option C: Using Postman or Insomnia

1. Create a new GET request
2. Set URL to: `https://localhost:7069/api/customers`
3. Disable SSL verification (Development)
4. Send request

## Sample Test Workflow

### Step 1: Create a Customer

```powershell
$body = @{
	firstName = "Alice"
	lastName = "Johnson"
} | ConvertTo-Json

$customer = Invoke-RestMethod -Uri "https://localhost:7069/api/customers" `
	-SkipCertificateCheck `
	-Method POST `
	-ContentType "application/json" `
	-Body $body

Write-Output $customer
```

### Step 2: Create a Contractor

```powershell
$body = @{
	name = "Tech Solutions Inc"
	rating = 4.8
} | ConvertTo-Json

$contractor = Invoke-RestMethod -Uri "https://localhost:7069/api/contractors" `
	-SkipCertificateCheck `
	-Method POST `
	-ContentType "application/json" `
	-Body $body

Write-Output $contractor
```

### Step 3: Create a Job

```powershell
$body = @{
	customerId = 1
	startDate = "2026-07-01T00:00:00Z"
	dueDate = "2026-07-15T00:00:00Z"
	budget = 5000
	description = "Build a responsive e-commerce website"
} | ConvertTo-Json

$job = Invoke-RestMethod -Uri "https://localhost:7069/api/jobs" `
	-SkipCertificateCheck `
	-Method POST `
	-ContentType "application/json" `
	-Body $body

Write-Output $job
```

### Step 4: Create a Job Offer

```powershell
$body = @{
	jobId = 1
	contractorId = 1
	price = 4500
} | ConvertTo-Json

$offer = Invoke-RestMethod -Uri "https://localhost:7069/api/joboffers" `
	-SkipCertificateCheck `
	-Method POST `
	-ContentType "application/json" `
	-Body $body

Write-Output $offer
```

### Step 5: Accept the Job Offer

```powershell
$job = Invoke-RestMethod -Uri "https://localhost:7069/api/jobs/1/accept-offer/1" `
	-SkipCertificateCheck `
	-Method POST

Write-Output $job
```

### Step 6: Verify Job is Accepted

```powershell
$acceptedJob = Invoke-RestMethod -Uri "https://localhost:7069/api/jobs/1" -SkipCertificateCheck
Write-Output $acceptedJob | Format-List
```

## Default Test Data (Auto-Seeded)

### Customers
1. John Smith
2. Jane Doe
3. Bob Johnson
4. Alice Williams

### Contractors
1. Tech Solutions Inc (Rating: 4.8)
2. Web Developers Co (Rating: 4.5)
3. Cloud Services Ltd (Rating: 4.9)
4. Mobile App Experts (Rating: 4.7)

## Project Structure Verification

```
M:\EBEB FILES\Visual Studio 2026\AMCS Code\MarketplaceOutsourcing\
├── MarketplaceOutsourcing.sln
├── MarketplaceOutsourcing.API\
│   ├── Controllers\ (4 controllers)
│   ├── Program.cs ✓
│   ├── appsettings.json ✓
│   └── marketplace.db (created on first run)
├── MarketplaceOutsourcing.Core\
│   ├── Models\ (4 entities)
│   ├── DTOs\ (4 DTO classes)
│   ├── Interfaces\ (5 repository interfaces)
│   └── Services\ (4 service interfaces)
├── MarketplaceOutsourcing.Data\
│   ├── Repositories\ (6 repository implementations)
│   ├── Services\ (4 service implementations)
│   ├── Caching\ (LRU cache)
│   └── MarketplaceDbContext.cs ✓
├── MarketplaceOutsourcing.Tests\
│   ├── Services\ (16 test files)
│   └── Models\ (1 validation test file)
└── README.md (API documentation)
```

## Troubleshooting

### "Port 7069 already in use"
```bash
# Use different port
dotnet run --project MarketplaceOutsourcing.API -- --urls "https://localhost:7070"
```

### "Database locked"
- Ensure only one API instance is running
- Delete `marketplace.db` and restart

### "Certificate error"
- Use `-SkipCertificateCheck` with PowerShell/curl for HTTPS
- Or use HTTP endpoint (http://localhost:5066)

### Tests fail to run
```bash
# Clean rebuild
dotnet clean
dotnet build
dotnet test
```

## Documentation Files

- **README.md** - Full API documentation and usage guide
- **IMPLEMENTATION_SUMMARY.md** - Project overview and architecture details
- **QUICK_START.md** - This file

## Key Features Verified ✓

- [x] RESTful API with 16 endpoints
- [x] 4 entity models with validation
- [x] Repository pattern with caching
- [x] LRU cache with O(1) operations
- [x] 25 unit tests (all passing)
- [x] SOLID principles
- [x] Input validation
- [x] SQLite database with indices
- [x] Dependency injection
- [x] Seed data on startup

## Performance Notes

- **Customer searches**: Indexed on LastName, cached in memory (10k limit)
- **Contractor searches**: Indexed on Name, cached in memory (100k limit)
- **Cache operations**: O(1) time complexity using Dictionary + LinkedList
- **Database**: SQLite with 6 strategic indices
- **Scalability**: Ready for 100k contractors and 10M+ customers

## Success Indicators

When running successfully, you should see:

1. **Build succeeds** with no errors
2. **25 tests pass** in ~2 seconds
3. **API starts** on https://localhost:7069
4. **GET /api/customers** returns 4 sample customers
5. **GET /api/contractors** returns 4 sample contractors
6. **Search endpoints** work with partial matches
7. **CRUD operations** complete without errors
8. **Job workflow** (create → offer → accept) works end-to-end

---

**Start the API now**:
```bash
dotnet run --project MarketplaceOutsourcing.API
```

**Then test an endpoint**:
```bash
curl -k "https://localhost:7069/api/customers"
```
