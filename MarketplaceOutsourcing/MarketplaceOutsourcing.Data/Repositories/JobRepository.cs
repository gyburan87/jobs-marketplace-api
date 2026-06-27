using Microsoft.EntityFrameworkCore;
using MarketplaceOutsourcing.Core.Interfaces;
using MarketplaceOutsourcing.Core.Models;

namespace MarketplaceOutsourcing.Data.Repositories
{
    public class JobRepository : IJobRepository
    {
        private readonly MarketplaceDbContext _context;

        public JobRepository(MarketplaceDbContext context)
        {
            _context = context;
        }

        public async Task<Job?> GetByIdAsync(int id)
        {
            return await _context.Jobs.FirstOrDefaultAsync(j => j.Id == id);
        }

        public async Task<IEnumerable<Job>> GetAllAsync()
        {
            return await _context.Jobs.ToListAsync();
        }

        public async Task AddAsync(Job entity)
        {
            entity.Validate();
            await _context.Jobs.AddAsync(entity);
            await _context.SaveChangesAsync();
        }

        public async Task UpdateAsync(Job entity)
        {
            entity.Validate();
            var existing = await _context.Jobs.FindAsync(entity.Id);
            if (existing == null)
                throw new InvalidOperationException($"Job with ID {entity.Id} not found.");

            _context.Entry(existing).CurrentValues.SetValues(entity);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(int id)
        {
            var job = await _context.Jobs.FindAsync(id);
            if (job == null)
                throw new InvalidOperationException($"Job with ID {id} not found.");

            _context.Jobs.Remove(job);
            await _context.SaveChangesAsync();
        }

        public async Task<IEnumerable<Job>> GetJobsByCustomerAsync(int customerId)
        {
            return await _context.Jobs
                .Where(j => j.CustomerId == customerId)
                .OrderByDescending(j => j.CreatedAt)
                .ToListAsync();
        }

        public async Task<IEnumerable<Job>> GetAvailableJobsAsync()
        {
            return await _context.Jobs
                .Where(j => j.AcceptedByContractorId == null)
                .OrderByDescending(j => j.CreatedAt)
                .ToListAsync();
        }
    }
}
