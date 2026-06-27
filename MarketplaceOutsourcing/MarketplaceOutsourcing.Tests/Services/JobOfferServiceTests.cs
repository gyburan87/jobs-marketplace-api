using Xunit;
using Moq;
using MarketplaceOutsourcing.Core.Interfaces;
using MarketplaceOutsourcing.Core.Models;
using MarketplaceOutsourcing.Data.Services;

namespace MarketplaceOutsourcing.Tests.Services
{
    public class JobOfferServiceTests
    {
        private readonly Mock<IJobOfferRepository> _mockJobOfferRepository;
        private readonly Mock<IJobRepository> _mockJobRepository;
        private readonly Mock<IContractorRepository> _mockContractorRepository;
        private readonly JobOfferService _service;

        public JobOfferServiceTests()
        {
            _mockJobOfferRepository = new Mock<IJobOfferRepository>();
            _mockJobRepository = new Mock<IJobRepository>();
            _mockContractorRepository = new Mock<IContractorRepository>();
            _service = new JobOfferService(_mockJobOfferRepository.Object, _mockJobRepository.Object, _mockContractorRepository.Object);
        }

        [Fact]
        public async Task GetJobOfferAsync_WithValidId_ReturnsJobOffer()
        {
            // Arrange
            var offerId = 1;
            var offer = new JobOffer { Id = offerId, JobId = 1, ContractorId = 1, Price = 3000 };
            _mockJobOfferRepository.Setup(r => r.GetByIdAsync(offerId)).ReturnsAsync(offer);

            // Act
            var result = await _service.GetJobOfferAsync(offerId);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(offerId, result.Id);
            Assert.Equal(3000, result.Price);
        }

        [Fact]
        public async Task CreateJobOfferAsync_WithValidData_CreatesOffer()
        {
            // Arrange
            var createDto = new MarketplaceOutsourcing.Core.DTOs.CreateJobOfferDTO
            {
                JobId = 1,
                ContractorId = 1,
                Price = 4000
            };
            var job = new Job
            {
                Id = 1,
                CustomerId = 1,
                StartDate = DateTime.UtcNow,
                DueDate = DateTime.UtcNow.AddDays(5),
                Budget = 5000,
                Description = "Test Job",
                AcceptedByContractorId = null
            };
            var contractor = new Contractor { Id = 1, Name = "Tech Solutions", Rating = 4.8 };

            _mockJobRepository.Setup(r => r.GetByIdAsync(1)).ReturnsAsync(job);
            _mockContractorRepository.Setup(r => r.GetByIdAsync(1)).ReturnsAsync(contractor);
            _mockJobOfferRepository.Setup(r => r.AddAsync(It.IsAny<JobOffer>())).Returns(Task.CompletedTask);

            // Act
            var result = await _service.CreateJobOfferAsync(createDto);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(1, result.JobId);
            Assert.Equal(1, result.ContractorId);
            Assert.Equal(4000, result.Price);
        }

        [Fact]
        public async Task CreateJobOfferAsync_WithAcceptedJob_ThrowsException()
        {
            // Arrange
            var createDto = new MarketplaceOutsourcing.Core.DTOs.CreateJobOfferDTO
            {
                JobId = 1,
                ContractorId = 1,
                Price = 4000
            };
            var job = new Job
            {
                Id = 1,
                CustomerId = 1,
                StartDate = DateTime.UtcNow,
                DueDate = DateTime.UtcNow.AddDays(5),
                Budget = 5000,
                Description = "Test Job",
                AcceptedByContractorId = 2 // Already accepted
            };

            _mockJobRepository.Setup(r => r.GetByIdAsync(1)).ReturnsAsync(job);

            // Act & Assert
            await Assert.ThrowsAsync<InvalidOperationException>(() => _service.CreateJobOfferAsync(createDto));
        }

        [Fact]
        public async Task GetOffersByJobAsync_ReturnsOffersForJob()
        {
            // Arrange
            var jobId = 1;
            var offers = new List<JobOffer>
            {
                new JobOffer { Id = 1, JobId = jobId, ContractorId = 1, Price = 3000 },
                new JobOffer { Id = 2, JobId = jobId, ContractorId = 2, Price = 3500 }
            };
            _mockJobOfferRepository.Setup(r => r.GetOffersByJobAsync(jobId)).ReturnsAsync(offers);

            // Act
            var result = await _service.GetOffersByJobAsync(jobId);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(2, result.Count());
        }
    }
}
