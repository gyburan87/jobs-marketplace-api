namespace MarketplaceOutsourcing.Core.Models
{
    public class Customer
    {
        public int Id { get; set; }
        public string FirstName { get; set; } = string.Empty;
        public string LastName { get; set; } = string.Empty;
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        public void Validate()
        {
            if (string.IsNullOrWhiteSpace(FirstName))
                throw new ArgumentException("FirstName is required and cannot be empty.", nameof(FirstName));
            if (string.IsNullOrWhiteSpace(LastName))
                throw new ArgumentException("LastName is required and cannot be empty.", nameof(LastName));
            if (FirstName.Length > 100)
                throw new ArgumentException("FirstName cannot exceed 100 characters.", nameof(FirstName));
            if (LastName.Length > 100)
                throw new ArgumentException("LastName cannot exceed 100 characters.", nameof(LastName));
        }
    }
}
