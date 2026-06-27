using Xunit;
using Moq;
using MarketplaceOutsourcing.Core.Interfaces;
using MarketplaceOutsourcing.Core.Models;
using MarketplaceOutsourcing.Data.Services;

namespace MarketplaceOutsourcing.Tests.Services
{
    public class CustomerServiceTests
    {
        private readonly Mock<ICustomerRepository> _mockRepository;
        private readonly CustomerService _service;

        public CustomerServiceTests()
        {
            _mockRepository = new Mock<ICustomerRepository>();
            _service = new CustomerService(_mockRepository.Object);
        }

        [Fact]
        public async Task GetCustomerAsync_WithValidId_ReturnsCustomer()
        {
            // Arrange
            var customerId = 1;
            var customer = new Customer { Id = customerId, FirstName = "John", LastName = "Doe" };
            _mockRepository.Setup(r => r.GetByIdAsync(customerId)).ReturnsAsync(customer);

            // Act
            var result = await _service.GetCustomerAsync(customerId);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(customerId, result.Id);
            Assert.Equal("John", result.FirstName);
            _mockRepository.Verify(r => r.GetByIdAsync(customerId), Times.Once);
        }

        [Fact]
        public async Task GetCustomerAsync_WithInvalidId_ReturnsNull()
        {
            // Arrange
            var customerId = 999;
            _mockRepository.Setup(r => r.GetByIdAsync(customerId)).ReturnsAsync((Customer)null!);

            // Act
            var result = await _service.GetCustomerAsync(customerId);

            // Assert
            Assert.Null(result);
        }

        [Fact]
        public async Task CreateCustomerAsync_WithValidData_CreatesCustomer()
        {
            // Arrange
            var createDto = new MarketplaceOutsourcing.Core.DTOs.CreateCustomerDTO
            {
                FirstName = "Jane",
                LastName = "Smith"
            };
            var customer = new Customer { Id = 1, FirstName = createDto.FirstName, LastName = createDto.LastName };
            _mockRepository.Setup(r => r.AddAsync(It.IsAny<Customer>())).Returns(Task.CompletedTask);

            // Act
            var result = await _service.CreateCustomerAsync(createDto);

            // Assert
            Assert.NotNull(result);
            Assert.Equal("Jane", result.FirstName);
            Assert.Equal("Smith", result.LastName);
            _mockRepository.Verify(r => r.AddAsync(It.IsAny<Customer>()), Times.Once);
        }

        [Fact]
        public async Task SearchCustomersByLastNameAsync_WithValidSearchTerm_ReturnsMatches()
        {
            // Arrange
            var searchTerm = "Smith";
            var customers = new List<Customer>
            {
                new Customer { Id = 1, FirstName = "John", LastName = "Smith" },
                new Customer { Id = 2, FirstName = "Jane", LastName = "Smithson" }
            };
            _mockRepository.Setup(r => r.SearchByLastNameAsync(searchTerm)).ReturnsAsync(customers);

            // Act
            var result = await _service.SearchCustomersByLastNameAsync(searchTerm);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(2, result.Count());
            _mockRepository.Verify(r => r.SearchByLastNameAsync(searchTerm), Times.Once);
        }
    }
}
