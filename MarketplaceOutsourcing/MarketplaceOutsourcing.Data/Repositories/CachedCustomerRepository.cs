using MarketplaceOutsourcing.Core.Interfaces;
using MarketplaceOutsourcing.Core.Models;
using MarketplaceOutsourcing.Data.Caching;

namespace MarketplaceOutsourcing.Data.Repositories
{
    /// <summary>
    /// Decorator pattern: adds LRU caching to CustomerRepository for performance.
    /// Hot customer data is cached to reduce database queries.
    /// </summary>
    public class CachedCustomerRepository : ICustomerRepository
    {
        private readonly ICustomerRepository _innerRepository;
        private readonly LRUCache<Customer> _cache;

        public CachedCustomerRepository(ICustomerRepository innerRepository, int cacheCapacity = 10000)
        {
            _innerRepository = innerRepository;
            _cache = new LRUCache<Customer>(cacheCapacity, innerRepository);
        }

        public async Task<Customer?> GetByIdAsync(int id)
        {
            if (_cache.TryGet(id, out var cached))
                return cached;

            var customer = await _innerRepository.GetByIdAsync(id);
            if (customer != null)
                _cache.Put(id, customer);

            return customer;
        }

        public async Task<IEnumerable<Customer>> GetAllAsync()
        {
            return await _innerRepository.GetAllAsync();
        }

        public async Task AddAsync(Customer entity)
        {
            await _innerRepository.AddAsync(entity);
            _cache.Put(entity.Id, entity);
        }

        public async Task UpdateAsync(Customer entity)
        {
            await _innerRepository.UpdateAsync(entity);
            _cache.Put(entity.Id, entity);
        }

        public async Task DeleteAsync(int id)
        {
            await _innerRepository.DeleteAsync(id);
            _cache.Remove(id);
        }

        public async Task<IEnumerable<Customer>> SearchByLastNameAsync(string lastNamePart)
        {
            return await _innerRepository.SearchByLastNameAsync(lastNamePart);
        }
    }
}
