using MarketplaceOutsourcing.Core.Models;

namespace MarketplaceOutsourcing.Core.Interfaces
{
    public interface IJobRepository : IRepository<Job>
    {
        Task<IEnumerable<Job>> GetJobsByCustomerAsync(int customerId);
        Task<IEnumerable<Job>> GetAvailableJobsAsync();
    }
}
