using MarketplaceOutsourcing.Core.DTOs;

namespace MarketplaceOutsourcing.Core.Services
{
    public interface IContractorService
    {
        Task<ContractorDTO?> GetContractorAsync(int id);
        Task<IEnumerable<ContractorDTO>> GetAllContractorsAsync();
        Task<ContractorDTO> CreateContractorAsync(CreateContractorDTO dto);
        Task<ContractorDTO> UpdateContractorAsync(int id, CreateContractorDTO dto);
        Task DeleteContractorAsync(int id);
        Task<IEnumerable<ContractorDTO>> SearchContractorsByNameAsync(string namePart);
    }
}
