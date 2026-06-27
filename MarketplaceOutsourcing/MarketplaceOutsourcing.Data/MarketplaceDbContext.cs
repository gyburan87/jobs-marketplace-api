using Microsoft.EntityFrameworkCore;
using MarketplaceOutsourcing.Core.Models;

namespace MarketplaceOutsourcing.Data
{
    public class MarketplaceDbContext : DbContext
    {
        public MarketplaceDbContext(DbContextOptions<MarketplaceDbContext> options)
            : base(options)
        {
        }

        public DbSet<Customer> Customers => Set<Customer>();
        public DbSet<Contractor> Contractors => Set<Contractor>();
        public DbSet<Job> Jobs => Set<Job>();
        public DbSet<JobOffer> JobOffers => Set<JobOffer>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            var defaultDateTime = new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc);

            // Customer configuration
            modelBuilder.Entity<Customer>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.Property(e => e.Id).ValueGeneratedOnAdd();
                entity.Property(e => e.FirstName).HasMaxLength(100).IsRequired();
                entity.Property(e => e.LastName).HasMaxLength(100).IsRequired();
                entity.Property(e => e.CreatedAt).HasDefaultValue(defaultDateTime);
                entity.HasIndex(e => e.LastName).HasName("IX_Customer_LastName");
            });

            // Contractor configuration
            modelBuilder.Entity<Contractor>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.Property(e => e.Id).ValueGeneratedOnAdd();
                entity.Property(e => e.Name).HasMaxLength(150).IsRequired();
                entity.Property(e => e.Rating).HasPrecision(3, 2);
                entity.Property(e => e.CreatedAt).HasDefaultValue(defaultDateTime);
                entity.HasIndex(e => e.Name).HasName("IX_Contractor_Name");
            });

            // Job configuration
            modelBuilder.Entity<Job>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.Property(e => e.Id).ValueGeneratedOnAdd();
                entity.Property(e => e.CustomerId).IsRequired();
                entity.Property(e => e.StartDate).IsRequired();
                entity.Property(e => e.DueDate).IsRequired();
                entity.Property(e => e.Budget).HasPrecision(18, 2);
                entity.Property(e => e.Description).HasMaxLength(2000).IsRequired();
                entity.Property(e => e.CreatedAt).HasDefaultValue(defaultDateTime);
                entity.HasIndex(e => e.CustomerId).HasName("IX_Job_CustomerId");
                entity.HasIndex(e => e.AcceptedByContractorId).HasName("IX_Job_AcceptedByContractorId");
            });

            // JobOffer configuration
            modelBuilder.Entity<JobOffer>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.Property(e => e.Id).ValueGeneratedOnAdd();
                entity.Property(e => e.JobId).IsRequired();
                entity.Property(e => e.ContractorId).IsRequired();
                entity.Property(e => e.Price).HasPrecision(18, 2).IsRequired();
                entity.Property(e => e.CreatedAt).HasDefaultValue(defaultDateTime);
                entity.HasIndex(e => new { e.JobId, e.ContractorId }).IsUnique().HasName("IX_JobOffer_Unique");
                entity.HasIndex(e => e.JobId).HasName("IX_JobOffer_JobId");
                entity.HasIndex(e => e.ContractorId).HasName("IX_JobOffer_ContractorId");
            });
        }
    }
}
