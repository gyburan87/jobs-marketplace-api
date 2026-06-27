namespace MarketplaceOutsourcing.Core.Models
{
    public class Contractor
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public double Rating { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        public void Validate()
        {
            if (string.IsNullOrWhiteSpace(Name))
                throw new ArgumentException("Name is required and cannot be empty.", nameof(Name));
            if (Name.Length > 150)
                throw new ArgumentException("Name cannot exceed 150 characters.", nameof(Name));
            if (Rating < 0 || Rating > 5)
                throw new ArgumentException("Rating must be between 0 and 5.", nameof(Rating));
        }
    }
}
