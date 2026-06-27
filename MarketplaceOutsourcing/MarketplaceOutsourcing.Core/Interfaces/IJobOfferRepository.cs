using MarketplaceOutsourcing.Core.Models;

namespace MarketplaceOutsourcing.Core.Interfaces
{
    public interface IJobOfferRepository : IRepository<JobOffer>
    {
        Task<IEnumerable<JobOffer>> GetOffersByJobAsync(int jobId);
        Task<IEnumerable<JobOffer>> GetOffersByContractorAsync(int contractorId);
        Task<JobOffer?> GetExistingOfferAsync(int jobId, int contractorId);
    }
}
