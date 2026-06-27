using MarketplaceOutsourcing.Core.DTOs;
using MarketplaceOutsourcing.Core.Interfaces;
using MarketplaceOutsourcing.Core.Models;
using MarketplaceOutsourcing.Core.Services;

namespace MarketplaceOutsourcing.Data.Services
{
    public class JobOfferService : IJobOfferService
    {
        private readonly IJobOfferRepository _jobOfferRepository;
        private readonly IJobRepository _jobRepository;
        private readonly IContractorRepository _contractorRepository;

        public JobOfferService(
            IJobOfferRepository jobOfferRepository,
            IJobRepository jobRepository,
            IContractorRepository contractorRepository)
        {
            _jobOfferRepository = jobOfferRepository;
            _jobRepository = jobRepository;
            _contractorRepository = contractorRepository;
        }

        public async Task<JobOfferDTO?> GetJobOfferAsync(int id)
        {
            var offer = await _jobOfferRepository.GetByIdAsync(id);
            return offer == null ? null : MapToDTO(offer);
        }

        public async Task<IEnumerable<JobOfferDTO>> GetAllJobOffersAsync()
        {
            var offers = await _jobOfferRepository.GetAllAsync();
            return offers.Select(MapToDTO).ToList();
        }

        public async Task<JobOfferDTO> CreateJobOfferAsync(CreateJobOfferDTO dto)
        {
            // Validate that job exists and is available
            var job = await _jobRepository.GetByIdAsync(dto.JobId);
            if (job == null)
                throw new InvalidOperationException($"Job with ID {dto.JobId} not found.");

            if (job.AcceptedByContractorId.HasValue)
                throw new InvalidOperationException("Job has already been accepted.");

            // Validate that contractor exists
            var contractor = await _contractorRepository.GetByIdAsync(dto.ContractorId);
            if (contractor == null)
                throw new InvalidOperationException($"Contractor with ID {dto.ContractorId} not found.");

            var offer = new JobOffer
            {
                JobId = dto.JobId,
                ContractorId = dto.ContractorId,
                Price = dto.Price
            };

            await _jobOfferRepository.AddAsync(offer);
            return MapToDTO(offer);
        }

        public async Task DeleteJobOfferAsync(int id)
        {
            await _jobOfferRepository.DeleteAsync(id);
        }

        public async Task<IEnumerable<JobOfferDTO>> GetOffersByJobAsync(int jobId)
        {
            var offers = await _jobOfferRepository.GetOffersByJobAsync(jobId);
            return offers.Select(MapToDTO).ToList();
        }

        public async Task<IEnumerable<JobOfferDTO>> GetOffersByContractorAsync(int contractorId)
        {
            var offers = await _jobOfferRepository.GetOffersByContractorAsync(contractorId);
            return offers.Select(MapToDTO).ToList();
        }

        private static JobOfferDTO MapToDTO(JobOffer offer)
        {
            return new JobOfferDTO
            {
                Id = offer.Id,
                JobId = offer.JobId,
                ContractorId = offer.ContractorId,
                Price = offer.Price,
                CreatedAt = offer.CreatedAt
            };
        }
    }
}
