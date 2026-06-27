using MarketplaceOutsourcing.Core.DTOs;

namespace MarketplaceOutsourcing.Core.Services
{
    public interface ICustomerService
    {
        Task<CustomerDTO?> GetCustomerAsync(int id);
        Task<IEnumerable<CustomerDTO>> GetAllCustomersAsync();
        Task<CustomerDTO> CreateCustomerAsync(CreateCustomerDTO dto);
        Task<CustomerDTO> UpdateCustomerAsync(int id, CreateCustomerDTO dto);
        Task DeleteCustomerAsync(int id);
        Task<IEnumerable<CustomerDTO>> SearchCustomersByLastNameAsync(string lastNamePart);
    }
}
