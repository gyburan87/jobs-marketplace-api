using MarketplaceOutsourcing.Core.DTOs;
using MarketplaceOutsourcing.Core.Interfaces;
using MarketplaceOutsourcing.Core.Models;
using MarketplaceOutsourcing.Core.Services;

namespace MarketplaceOutsourcing.Data.Services
{
    public class JobService : IJobService
    {
        private readonly IJobRepository _jobRepository;
        private readonly IJobOfferRepository _jobOfferRepository;
        private readonly ICustomerRepository _customerRepository;

        public JobService(
            IJobRepository jobRepository,
            IJobOfferRepository jobOfferRepository,
            ICustomerRepository customerRepository)
        {
            _jobRepository = jobRepository;
            _jobOfferRepository = jobOfferRepository;
            _customerRepository = customerRepository;
        }

        public async Task<JobDTO?> GetJobAsync(int id)
        {
            var job = await _jobRepository.GetByIdAsync(id);
            return job == null ? null : MapToDTO(job);
        }

        public async Task<IEnumerable<JobDTO>> GetAllJobsAsync()
        {
            var jobs = await _jobRepository.GetAllAsync();
            return jobs.Select(MapToDTO).ToList();
        }

        public async Task<JobDTO> CreateJobAsync(CreateJobDTO dto)
        {
            // Validate that customer exists
            var customer = await _customerRepository.GetByIdAsync(dto.CustomerId);
            if (customer == null)
                throw new InvalidOperationException($"Customer with ID {dto.CustomerId} not found.");

            var job = new Job
            {
                CustomerId = dto.CustomerId,
                StartDate = dto.StartDate,
                DueDate = dto.DueDate,
                Budget = dto.Budget,
                Description = dto.Description
            };

            await _jobRepository.AddAsync(job);
            return MapToDTO(job);
        }

        public async Task<JobDTO> UpdateJobAsync(int id, UpdateJobDTO dto)
        {
            var existing = await _jobRepository.GetByIdAsync(id);
            if (existing == null)
                throw new InvalidOperationException($"Job with ID {id} not found.");

            // Cannot update a job that has been accepted
            if (existing.AcceptedByContractorId.HasValue)
                throw new InvalidOperationException("Cannot update a job that has already been accepted.");

            existing.StartDate = dto.StartDate;
            existing.DueDate = dto.DueDate;
            existing.Budget = dto.Budget;
            existing.Description = dto.Description;

            await _jobRepository.UpdateAsync(existing);
            return MapToDTO(existing);
        }

        public async Task DeleteJobAsync(int id)
        {
            var job = await _jobRepository.GetByIdAsync(id);
            if (job == null)
                throw new InvalidOperationException($"Job with ID {id} not found.");

            if (job.AcceptedByContractorId.HasValue)
                throw new InvalidOperationException("Cannot delete a job that has been accepted.");

            await _jobRepository.DeleteAsync(id);
        }

        public async Task<IEnumerable<JobDTO>> GetJobsByCustomerAsync(int customerId)
        {
            var jobs = await _jobRepository.GetJobsByCustomerAsync(customerId);
            return jobs.Select(MapToDTO).ToList();
        }

        public async Task<IEnumerable<JobDTO>> GetAvailableJobsAsync()
        {
            var jobs = await _jobRepository.GetAvailableJobsAsync();
            return jobs.Select(MapToDTO).ToList();
        }

        public async Task<JobDTO> AcceptJobOfferAsync(int jobId, int jobOfferId)
        {
            var job = await _jobRepository.GetByIdAsync(jobId);
            if (job == null)
                throw new InvalidOperationException($"Job with ID {jobId} not found.");

            if (job.AcceptedByContractorId.HasValue)
                throw new InvalidOperationException("Job has already been accepted.");

            var offer = await _jobOfferRepository.GetByIdAsync(jobOfferId);
            if (offer == null)
                throw new InvalidOperationException($"JobOffer with ID {jobOfferId} not found.");

            if (offer.JobId != jobId)
                throw new InvalidOperationException("JobOffer does not belong to this Job.");

            job.AcceptedByContractorId = offer.ContractorId;
            await _jobRepository.UpdateAsync(job);

            return MapToDTO(job);
        }

        private static JobDTO MapToDTO(Job job)
        {
            return new JobDTO
            {
                Id = job.Id,
                CustomerId = job.CustomerId,
                StartDate = job.StartDate,
                DueDate = job.DueDate,
                Budget = job.Budget,
                Description = job.Description,
                AcceptedByContractorId = job.AcceptedByContractorId,
                CreatedAt = job.CreatedAt
            };
        }
    }
}
