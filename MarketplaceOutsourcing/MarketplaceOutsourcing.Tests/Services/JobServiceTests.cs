using Xunit;
using Moq;
using MarketplaceOutsourcing.Core.Interfaces;
using MarketplaceOutsourcing.Core.Models;
using MarketplaceOutsourcing.Data.Services;

namespace MarketplaceOutsourcing.Tests.Services
{
    public class JobServiceTests
    {
        private readonly Mock<IJobRepository> _mockJobRepository;
        private readonly Mock<IJobOfferRepository> _mockJobOfferRepository;
        private readonly Mock<ICustomerRepository> _mockCustomerRepository;
        private readonly JobService _service;

        public JobServiceTests()
        {
            _mockJobRepository = new Mock<IJobRepository>();
            _mockJobOfferRepository = new Mock<IJobOfferRepository>();
            _mockCustomerRepository = new Mock<ICustomerRepository>();
            _service = new JobService(_mockJobRepository.Object, _mockJobOfferRepository.Object, _mockCustomerRepository.Object);
        }

        [Fact]
        public async Task GetJobAsync_WithValidId_ReturnsJob()
        {
            // Arrange
            var jobId = 1;
            var job = new Job
            {
                Id = jobId,
                CustomerId = 1,
                StartDate = DateTime.UtcNow,
                DueDate = DateTime.UtcNow.AddDays(5),
                Budget = 1000,
                Description = "Web Development"
            };
            _mockJobRepository.Setup(r => r.GetByIdAsync(jobId)).ReturnsAsync(job);

            // Act
            var result = await _service.GetJobAsync(jobId);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(jobId, result.Id);
            Assert.Equal("Web Development", result.Description);
        }

        [Fact]
        public async Task CreateJobAsync_WithValidData_CreatesJob()
        {
            // Arrange
            var createDto = new MarketplaceOutsourcing.Core.DTOs.CreateJobDTO
            {
                CustomerId = 1,
                StartDate = DateTime.UtcNow,
                DueDate = DateTime.UtcNow.AddDays(10),
                Budget = 5000,
                Description = "Mobile App Development"
            };
            var customer = new Customer { Id = 1, FirstName = "John", LastName = "Doe" };
            _mockCustomerRepository.Setup(r => r.GetByIdAsync(1)).ReturnsAsync(customer);
            _mockJobRepository.Setup(r => r.AddAsync(It.IsAny<Job>())).Returns(Task.CompletedTask);

            // Act
            var result = await _service.CreateJobAsync(createDto);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(1, result.CustomerId);
            Assert.Equal("Mobile App Development", result.Description);
        }

        [Fact]
        public async Task CreateJobAsync_WithNonexistentCustomer_ThrowsException()
        {
            // Arrange
            var createDto = new MarketplaceOutsourcing.Core.DTOs.CreateJobDTO
            {
                CustomerId = 999,
                StartDate = DateTime.UtcNow,
                DueDate = DateTime.UtcNow.AddDays(10),
                Budget = 5000,
                Description = "Test Job"
            };
            _mockCustomerRepository.Setup(r => r.GetByIdAsync(999)).ReturnsAsync((Customer)null!);

            // Act & Assert
            await Assert.ThrowsAsync<InvalidOperationException>(() => _service.CreateJobAsync(createDto));
        }

        [Fact]
        public async Task GetAvailableJobsAsync_ReturnsUnacceptedJobs()
        {
            // Arrange
            var jobs = new List<Job>
            {
                new Job { Id = 1, CustomerId = 1, StartDate = DateTime.UtcNow, DueDate = DateTime.UtcNow.AddDays(5), Budget = 1000, Description = "Job 1", AcceptedByContractorId = null },
                new Job { Id = 2, CustomerId = 1, StartDate = DateTime.UtcNow, DueDate = DateTime.UtcNow.AddDays(5), Budget = 2000, Description = "Job 2", AcceptedByContractorId = null }
            };
            _mockJobRepository.Setup(r => r.GetAvailableJobsAsync()).ReturnsAsync(jobs);

            // Act
            var result = await _service.GetAvailableJobsAsync();

            // Assert
            Assert.NotNull(result);
            Assert.Equal(2, result.Count());
        }
    }
}
