using MarketplaceOutsourcing.Core.DTOs;
using MarketplaceOutsourcing.Core.Interfaces;
using MarketplaceOutsourcing.Core.Models;
using MarketplaceOutsourcing.Core.Services;

namespace MarketplaceOutsourcing.Data.Services
{
    public class CustomerService : ICustomerService
    {
        private readonly ICustomerRepository _repository;

        public CustomerService(ICustomerRepository repository)
        {
            _repository = repository;
        }

        public async Task<CustomerDTO?> GetCustomerAsync(int id)
        {
            var customer = await _repository.GetByIdAsync(id);
            return customer == null ? null : MapToDTO(customer);
        }

        public async Task<IEnumerable<CustomerDTO>> GetAllCustomersAsync()
        {
            var customers = await _repository.GetAllAsync();
            return customers.Select(MapToDTO).ToList();
        }

        public async Task<CustomerDTO> CreateCustomerAsync(CreateCustomerDTO dto)
        {
            var customer = new Customer
            {
                FirstName = dto.FirstName,
                LastName = dto.LastName
            };

            await _repository.AddAsync(customer);
            return MapToDTO(customer);
        }

        public async Task<CustomerDTO> UpdateCustomerAsync(int id, CreateCustomerDTO dto)
        {
            var existing = await _repository.GetByIdAsync(id);
            if (existing == null)
                throw new InvalidOperationException($"Customer with ID {id} not found.");

            existing.FirstName = dto.FirstName;
            existing.LastName = dto.LastName;

            await _repository.UpdateAsync(existing);
            return MapToDTO(existing);
        }

        public async Task DeleteCustomerAsync(int id)
        {
            await _repository.DeleteAsync(id);
        }

        public async Task<IEnumerable<CustomerDTO>> SearchCustomersByLastNameAsync(string lastNamePart)
        {
            var customers = await _repository.SearchByLastNameAsync(lastNamePart);
            return customers.Select(MapToDTO).ToList();
        }

        private static CustomerDTO MapToDTO(Customer customer)
        {
            return new CustomerDTO
            {
                Id = customer.Id,
                FirstName = customer.FirstName,
                LastName = customer.LastName,
                CreatedAt = customer.CreatedAt
            };
        }
    }
}
