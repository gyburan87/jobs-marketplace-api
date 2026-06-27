using Microsoft.EntityFrameworkCore;
using MarketplaceOutsourcing.Core.Interfaces;
using MarketplaceOutsourcing.Core.Models;

namespace MarketplaceOutsourcing.Data.Repositories
{
    public class ContractorRepository : IContractorRepository
    {
        private readonly MarketplaceDbContext _context;

        public ContractorRepository(MarketplaceDbContext context)
        {
            _context = context;
        }

        public async Task<Contractor?> GetByIdAsync(int id)
        {
            return await _context.Contractors.FirstOrDefaultAsync(c => c.Id == id);
        }

        public async Task<IEnumerable<Contractor>> GetAllAsync()
        {
            return await _context.Contractors.ToListAsync();
        }

        public async Task AddAsync(Contractor entity)
        {
            entity.Validate();
            await _context.Contractors.AddAsync(entity);
            await _context.SaveChangesAsync();
        }

        public async Task UpdateAsync(Contractor entity)
        {
            entity.Validate();
            var existing = await _context.Contractors.FindAsync(entity.Id);
            if (existing == null)
                throw new InvalidOperationException($"Contractor with ID {entity.Id} not found.");

            _context.Entry(existing).CurrentValues.SetValues(entity);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(int id)
        {
            var contractor = await _context.Contractors.FindAsync(id);
            if (contractor == null)
                throw new InvalidOperationException($"Contractor with ID {id} not found.");

            _context.Contractors.Remove(contractor);
            await _context.SaveChangesAsync();
        }

        public async Task<IEnumerable<Contractor>> SearchByNameAsync(string namePart)
        {
            if (string.IsNullOrWhiteSpace(namePart))
                return await GetAllAsync();

            return await _context.Contractors
                .Where(c => c.Name.Contains(namePart))
                .OrderBy(c => c.Name)
                .ToListAsync();
        }
    }
}
