using MarketplaceOutsourcing.Core.Models;

namespace MarketplaceOutsourcing.Core.Interfaces
{
    public interface IContractorRepository : IRepository<Contractor>
    {
        Task<IEnumerable<Contractor>> SearchByNameAsync(string namePart);
        Task<Contractor?> GetByIdAsync(int id);
    }
}
