using Microsoft.EntityFrameworkCore;
using MarketplaceOutsourcing.Core.Interfaces;
using MarketplaceOutsourcing.Core.Services;
using MarketplaceOutsourcing.Data;
using MarketplaceOutsourcing.Data.Repositories;
using MarketplaceOutsourcing.Data.Services;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// Configure DbContext
builder.Services.AddDbContext<MarketplaceDbContext>(options =>
{
    options.UseSqlite(builder.Configuration.GetConnectionString("DefaultConnection") ?? 
        "Data Source=marketplace.db");
    options.ConfigureWarnings(w => w.Ignore(Microsoft.EntityFrameworkCore.Diagnostics.RelationalEventId.PendingModelChangesWarning));
});

// Register repositories
builder.Services.AddScoped<ICustomerRepository>(provider =>
{
    var dbContext = provider.GetRequiredService<MarketplaceDbContext>();
    var baseRepository = new CustomerRepository(dbContext);
    return new CachedCustomerRepository(baseRepository, 10000);
});

builder.Services.AddScoped<IContractorRepository>(provider =>
{
    var dbContext = provider.GetRequiredService<MarketplaceDbContext>();
    var baseRepository = new ContractorRepository(dbContext);
    return new CachedContractorRepository(baseRepository, 100000);
});

builder.Services.AddScoped<IJobRepository, JobRepository>();
builder.Services.AddScoped<IJobOfferRepository, JobOfferRepository>();

// Register services
builder.Services.AddScoped<ICustomerService, CustomerService>();
builder.Services.AddScoped<IContractorService, ContractorService>();
builder.Services.AddScoped<IJobService, JobService>();
builder.Services.AddScoped<IJobOfferService, JobOfferService>();

builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAll", policy =>
    {
        policy.AllowAnyOrigin()
            .AllowAnyMethod()
            .AllowAnyHeader();
    });
});

var app = builder.Build();

// Apply database migrations on startup
using (var scope = app.Services.CreateScope())
{
    var dbContext = scope.ServiceProvider.GetRequiredService<MarketplaceDbContext>();
    dbContext.Database.Migrate();

    // Seed initial data if needed
    await SeedData(dbContext);
}

// Configure the HTTP request pipeline
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.UseCors("AllowAll");
app.MapControllers();

app.Run();

static async Task SeedData(MarketplaceDbContext context)
{
    // Only seed if database is empty
    if (context.Customers.Any() || context.Contractors.Any())
        return;

    // Add sample customers
    var customers = new[]
    {
        new MarketplaceOutsourcing.Core.Models.Customer { FirstName = "John", LastName = "Smith" },
        new MarketplaceOutsourcing.Core.Models.Customer { FirstName = "Jane", LastName = "Doe" },
        new MarketplaceOutsourcing.Core.Models.Customer { FirstName = "Bob", LastName = "Johnson" },
        new MarketplaceOutsourcing.Core.Models.Customer { FirstName = "Alice", LastName = "Williams" },
    };

    await context.Customers.AddRangeAsync(customers);

    // Add sample contractors
    var contractors = new[]
    {
        new MarketplaceOutsourcing.Core.Models.Contractor { Name = "Tech Solutions Inc", Rating = 4.8 },
        new MarketplaceOutsourcing.Core.Models.Contractor { Name = "Web Developers Co", Rating = 4.5 },
        new MarketplaceOutsourcing.Core.Models.Contractor { Name = "Cloud Services Ltd", Rating = 4.9 },
        new MarketplaceOutsourcing.Core.Models.Contractor { Name = "Mobile App Experts", Rating = 4.7 },
    };

    await context.Contractors.AddRangeAsync(contractors);

    await context.SaveChangesAsync();
}
