using MarketplaceOutsourcing.Core.DTOs;
using MarketplaceOutsourcing.Core.Interfaces;
using MarketplaceOutsourcing.Core.Models;
using MarketplaceOutsourcing.Core.Services;

namespace MarketplaceOutsourcing.Data.Services
{
    public class ContractorService : IContractorService
    {
        private readonly IContractorRepository _repository;

        public ContractorService(IContractorRepository repository)
        {
            _repository = repository;
        }

        public async Task<ContractorDTO?> GetContractorAsync(int id)
        {
            var contractor = await _repository.GetByIdAsync(id);
            return contractor == null ? null : MapToDTO(contractor);
        }

        public async Task<IEnumerable<ContractorDTO>> GetAllContractorsAsync()
        {
            var contractors = await _repository.GetAllAsync();
            return contractors.Select(MapToDTO).ToList();
        }

        public async Task<ContractorDTO> CreateContractorAsync(CreateContractorDTO dto)
        {
            var contractor = new Contractor
            {
                Name = dto.Name,
                Rating = dto.Rating
            };

            await _repository.AddAsync(contractor);
            return MapToDTO(contractor);
        }

        public async Task<ContractorDTO> UpdateContractorAsync(int id, CreateContractorDTO dto)
        {
            var existing = await _repository.GetByIdAsync(id);
            if (existing == null)
                throw new InvalidOperationException($"Contractor with ID {id} not found.");

            existing.Name = dto.Name;
            existing.Rating = dto.Rating;

            await _repository.UpdateAsync(existing);
            return MapToDTO(existing);
        }

        public async Task DeleteContractorAsync(int id)
        {
            await _repository.DeleteAsync(id);
        }

        public async Task<IEnumerable<ContractorDTO>> SearchContractorsByNameAsync(string namePart)
        {
            var contractors = await _repository.SearchByNameAsync(namePart);
            return contractors.Select(MapToDTO).ToList();
        }

        private static ContractorDTO MapToDTO(Contractor contractor)
        {
            return new ContractorDTO
            {
                Id = contractor.Id,
                Name = contractor.Name,
                Rating = contractor.Rating,
                CreatedAt = contractor.CreatedAt
            };
        }
    }
}
