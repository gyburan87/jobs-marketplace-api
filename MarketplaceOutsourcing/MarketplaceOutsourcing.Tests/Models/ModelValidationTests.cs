using Xunit;
using MarketplaceOutsourcing.Core.Models;

namespace MarketplaceOutsourcing.Tests.Models
{
    public class ModelValidationTests
    {
        [Fact]
        public void Customer_WithValidData_PassesValidation()
        {
            // Arrange
            var customer = new Customer { FirstName = "John", LastName = "Doe" };

            // Act & Assert
            customer.Validate(); // Should not throw
        }

        [Fact]
        public void Customer_WithEmptyFirstName_ThrowsException()
        {
            // Arrange
            var customer = new Customer { FirstName = "", LastName = "Doe" };

            // Act & Assert
            Assert.Throws<ArgumentException>(() => customer.Validate());
        }

        [Fact]
        public void Customer_WithLongFirstName_ThrowsException()
        {
            // Arrange
            var customer = new Customer { FirstName = new string('a', 101), LastName = "Doe" };

            // Act & Assert
            Assert.Throws<ArgumentException>(() => customer.Validate());
        }

        [Fact]
        public void Contractor_WithValidData_PassesValidation()
        {
            // Arrange
            var contractor = new Contractor { Name = "Tech Solutions", Rating = 4.5 };

            // Act & Assert
            contractor.Validate(); // Should not throw
        }

        [Fact]
        public void Contractor_WithInvalidRating_ThrowsException()
        {
            // Arrange
            var contractor = new Contractor { Name = "Tech Solutions", Rating = 5.5 };

            // Act & Assert
            Assert.Throws<ArgumentException>(() => contractor.Validate());
        }

        [Fact]
        public void Job_WithValidData_PassesValidation()
        {
            // Arrange
            var startDate = DateTime.UtcNow;
            var dueDate = startDate.AddDays(5);
            var job = new Job
            {
                CustomerId = 1,
                StartDate = startDate,
                DueDate = dueDate,
                Budget = 1000,
                Description = "Test Job"
            };

            // Act & Assert
            job.Validate(); // Should not throw
        }

        [Fact]
        public void Job_WithDueDateBeforeStartDate_ThrowsException()
        {
            // Arrange
            var startDate = DateTime.UtcNow;
            var dueDate = startDate.AddDays(-5);
            var job = new Job
            {
                CustomerId = 1,
                StartDate = startDate,
                DueDate = dueDate,
                Budget = 1000,
                Description = "Test Job"
            };

            // Act & Assert
            Assert.Throws<ArgumentException>(() => job.Validate());
        }

        [Fact]
        public void Job_WithZeroBudget_ThrowsException()
        {
            // Arrange
            var startDate = DateTime.UtcNow;
            var job = new Job
            {
                CustomerId = 1,
                StartDate = startDate,
                DueDate = startDate.AddDays(5),
                Budget = 0,
                Description = "Test Job"
            };

            // Act & Assert
            Assert.Throws<ArgumentException>(() => job.Validate());
        }

        [Fact]
        public void JobOffer_WithValidData_PassesValidation()
        {
            // Arrange
            var offer = new JobOffer { JobId = 1, ContractorId = 1, Price = 3000 };

            // Act & Assert
            offer.Validate(); // Should not throw
        }

        [Fact]
        public void JobOffer_WithNegativePrice_ThrowsException()
        {
            // Arrange
            var offer = new JobOffer { JobId = 1, ContractorId = 1, Price = -100 };

            // Act & Assert
            Assert.Throws<ArgumentException>(() => offer.Validate());
        }
    }
}
