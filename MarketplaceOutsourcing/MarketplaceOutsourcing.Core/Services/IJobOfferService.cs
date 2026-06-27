using MarketplaceOutsourcing.Core.DTOs;

namespace MarketplaceOutsourcing.Core.Services
{
    public interface IJobOfferService
    {
        Task<JobOfferDTO?> GetJobOfferAsync(int id);
        Task<IEnumerable<JobOfferDTO>> GetAllJobOffersAsync();
        Task<JobOfferDTO> CreateJobOfferAsync(CreateJobOfferDTO dto);
        Task DeleteJobOfferAsync(int id);
        Task<IEnumerable<JobOfferDTO>> GetOffersByJobAsync(int jobId);
        Task<IEnumerable<JobOfferDTO>> GetOffersByContractorAsync(int contractorId);
    }
}
