using MarketplaceOutsourcing.Core.Models;

namespace MarketplaceOutsourcing.Core.Interfaces
{
    public interface ICustomerRepository : IRepository<Customer>
    {
        Task<IEnumerable<Customer>> SearchByLastNameAsync(string lastNamePart);
    }
}
