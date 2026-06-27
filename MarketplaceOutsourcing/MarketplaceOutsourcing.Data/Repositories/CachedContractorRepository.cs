using MarketplaceOutsourcing.Core.Interfaces;
using MarketplaceOutsourcing.Core.Models;
using MarketplaceOutsourcing.Data.Caching;

namespace MarketplaceOutsourcing.Data.Repositories
{
    /// <summary>
    /// Decorator pattern: adds LRU caching to ContractorRepository for performance.
    /// Hot contractor data is cached to reduce database queries.
    /// </summary>
    public class CachedContractorRepository : IContractorRepository
    {
        private readonly IContractorRepository _innerRepository;
        private readonly LRUCache<Contractor> _cache;

        public CachedContractorRepository(IContractorRepository innerRepository, int cacheCapacity = 100000)
        {
            _innerRepository = innerRepository;
            _cache = new LRUCache<Contractor>(cacheCapacity, innerRepository);
        }

        public async Task<Contractor?> GetByIdAsync(int id)
        {
            if (_cache.TryGet(id, out var cached))
                return cached;

            var contractor = await _innerRepository.GetByIdAsync(id);
            if (contractor != null)
                _cache.Put(id, contractor);

            return contractor;
        }

        public async Task<IEnumerable<Contractor>> GetAllAsync()
        {
            return await _innerRepository.GetAllAsync();
        }

        public async Task AddAsync(Contractor entity)
        {
            await _innerRepository.AddAsync(entity);
            _cache.Put(entity.Id, entity);
        }

        public async Task UpdateAsync(Contractor entity)
        {
            await _innerRepository.UpdateAsync(entity);
            _cache.Put(entity.Id, entity);
        }

        public async Task DeleteAsync(int id)
        {
            await _innerRepository.DeleteAsync(id);
            _cache.Remove(id);
        }

        public async Task<IEnumerable<Contractor>> SearchByNameAsync(string namePart)
        {
            return await _innerRepository.SearchByNameAsync(namePart);
        }
    }
}
