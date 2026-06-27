using Microsoft.EntityFrameworkCore;
using MarketplaceOutsourcing.Core.Interfaces;
using MarketplaceOutsourcing.Core.Models;

namespace MarketplaceOutsourcing.Data.Repositories
{
    public class JobOfferRepository : IJobOfferRepository
    {
        private readonly MarketplaceDbContext _context;

        public JobOfferRepository(MarketplaceDbContext context)
        {
            _context = context;
        }

        public async Task<JobOffer?> GetByIdAsync(int id)
        {
            return await _context.JobOffers.FirstOrDefaultAsync(o => o.Id == id);
        }

        public async Task<IEnumerable<JobOffer>> GetAllAsync()
        {
            return await _context.JobOffers.ToListAsync();
        }

        public async Task AddAsync(JobOffer entity)
        {
            entity.Validate();

            // Check for duplicate offer
            var existing = await _context.JobOffers
                .FirstOrDefaultAsync(o => o.JobId == entity.JobId && o.ContractorId == entity.ContractorId);

            if (existing != null)
                throw new InvalidOperationException($"Contractor {entity.ContractorId} has already made an offer for Job {entity.JobId}.");

            await _context.JobOffers.AddAsync(entity);
            await _context.SaveChangesAsync();
        }

        public async Task UpdateAsync(JobOffer entity)
        {
            entity.Validate();
            var existing = await _context.JobOffers.FindAsync(entity.Id);
            if (existing == null)
                throw new InvalidOperationException($"JobOffer with ID {entity.Id} not found.");

            _context.Entry(existing).CurrentValues.SetValues(entity);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(int id)
        {
            var offer = await _context.JobOffers.FindAsync(id);
            if (offer == null)
                throw new InvalidOperationException($"JobOffer with ID {id} not found.");

            _context.JobOffers.Remove(offer);
            await _context.SaveChangesAsync();
        }

        public async Task<IEnumerable<JobOffer>> GetOffersByJobAsync(int jobId)
        {
            return await _context.JobOffers
                .Where(o => o.JobId == jobId)
                .OrderBy(o => o.Price)
                .ToListAsync();
        }

        public async Task<IEnumerable<JobOffer>> GetOffersByContractorAsync(int contractorId)
        {
            return await _context.JobOffers
                .Where(o => o.ContractorId == contractorId)
                .OrderByDescending(o => o.CreatedAt)
                .ToListAsync();
        }

        public async Task<JobOffer?> GetExistingOfferAsync(int jobId, int contractorId)
        {
            return await _context.JobOffers
                .FirstOrDefaultAsync(o => o.JobId == jobId && o.ContractorId == contractorId);
        }
    }
}
