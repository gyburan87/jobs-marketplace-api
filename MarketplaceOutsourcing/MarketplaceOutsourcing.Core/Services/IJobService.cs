using MarketplaceOutsourcing.Core.DTOs;

namespace MarketplaceOutsourcing.Core.Services
{
    public interface IJobService
    {
        Task<JobDTO?> GetJobAsync(int id);
        Task<IEnumerable<JobDTO>> GetAllJobsAsync();
        Task<JobDTO> CreateJobAsync(CreateJobDTO dto);
        Task<JobDTO> UpdateJobAsync(int id, UpdateJobDTO dto);
        Task DeleteJobAsync(int id);
        Task<IEnumerable<JobDTO>> GetJobsByCustomerAsync(int customerId);
        Task<IEnumerable<JobDTO>> GetAvailableJobsAsync();
        Task<JobDTO> AcceptJobOfferAsync(int jobId, int jobOfferId);
    }
}
