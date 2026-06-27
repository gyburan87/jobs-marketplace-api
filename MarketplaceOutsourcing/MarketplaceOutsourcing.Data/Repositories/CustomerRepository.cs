using Microsoft.EntityFrameworkCore;
using MarketplaceOutsourcing.Core.Interfaces;
using MarketplaceOutsourcing.Core.Models;

namespace MarketplaceOutsourcing.Data.Repositories
{
    public class CustomerRepository : ICustomerRepository
    {
        private readonly MarketplaceDbContext _context;

        public CustomerRepository(MarketplaceDbContext context)
        {
            _context = context;
        }

        public async Task<Customer?> GetByIdAsync(int id)
        {
            return await _context.Customers.FirstOrDefaultAsync(c => c.Id == id);
        }

        public async Task<IEnumerable<Customer>> GetAllAsync()
        {
            return await _context.Customers.ToListAsync();
        }

        public async Task AddAsync(Customer entity)
        {
            entity.Validate();
            await _context.Customers.AddAsync(entity);
            await _context.SaveChangesAsync();
        }

        public async Task UpdateAsync(Customer entity)
        {
            entity.Validate();
            var existing = await _context.Customers.FindAsync(entity.Id);
            if (existing == null)
                throw new InvalidOperationException($"Customer with ID {entity.Id} not found.");

            _context.Entry(existing).CurrentValues.SetValues(entity);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(int id)
        {
            var customer = await _context.Customers.FindAsync(id);
            if (customer == null)
                throw new InvalidOperationException($"Customer with ID {id} not found.");

            _context.Customers.Remove(customer);
            await _context.SaveChangesAsync();
        }

        public async Task<IEnumerable<Customer>> SearchByLastNameAsync(string lastNamePart)
        {
            if (string.IsNullOrWhiteSpace(lastNamePart))
                return await GetAllAsync();

            return await _context.Customers
                .Where(c => c.LastName.Contains(lastNamePart))
                .OrderBy(c => c.LastName)
                .ToListAsync();
        }
    }
}
