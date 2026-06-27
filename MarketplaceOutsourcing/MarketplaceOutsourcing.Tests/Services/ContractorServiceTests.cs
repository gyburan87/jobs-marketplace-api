using Xunit;
using Moq;
using MarketplaceOutsourcing.Core.Interfaces;
using MarketplaceOutsourcing.Core.Models;
using MarketplaceOutsourcing.Data.Services;

namespace MarketplaceOutsourcing.Tests.Services
{
    public class ContractorServiceTests
    {
        private readonly Mock<IContractorRepository> _mockRepository;
        private readonly ContractorService _service;

        public ContractorServiceTests()
        {
            _mockRepository = new Mock<IContractorRepository>();
            _service = new ContractorService(_mockRepository.Object);
        }

        [Fact]
        public async Task GetContractorAsync_WithValidId_ReturnsContractor()
        {
            // Arrange
            var contractorId = 1;
            var contractor = new Contractor { Id = contractorId, Name = "Tech Solutions", Rating = 4.8 };
            _mockRepository.Setup(r => r.GetByIdAsync(contractorId)).ReturnsAsync(contractor);

            // Act
            var result = await _service.GetContractorAsync(contractorId);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(contractorId, result.Id);
            Assert.Equal("Tech Solutions", result.Name);
            Assert.Equal(4.8, result.Rating);
        }

        [Fact]
        public async Task CreateContractorAsync_WithValidData_CreatesContractor()
        {
            // Arrange
            var createDto = new MarketplaceOutsourcing.Core.DTOs.CreateContractorDTO
            {
                Name = "Web Developers Co",
                Rating = 4.5
            };
            _mockRepository.Setup(r => r.AddAsync(It.IsAny<Contractor>())).Returns(Task.CompletedTask);

            // Act
            var result = await _service.CreateContractorAsync(createDto);

            // Assert
            Assert.NotNull(result);
            Assert.Equal("Web Developers Co", result.Name);
            Assert.Equal(4.5, result.Rating);
        }

        [Fact]
        public async Task SearchContractorsByNameAsync_WithValidSearchTerm_ReturnsMatches()
        {
            // Arrange
            var searchTerm = "Tech";
            var contractors = new List<Contractor>
            {
                new Contractor { Id = 1, Name = "Tech Solutions", Rating = 4.8 },
                new Contractor { Id = 2, Name = "TechNow Inc", Rating = 4.6 }
            };
            _mockRepository.Setup(r => r.SearchByNameAsync(searchTerm)).ReturnsAsync(contractors);

            // Act
            var result = await _service.SearchContractorsByNameAsync(searchTerm);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(2, result.Count());
        }
    }
}
