namespace MarketplaceOutsourcing.Core.Models
{
    public class Job
    {
        public int Id { get; set; }
        public int CustomerId { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime DueDate { get; set; }
        public decimal Budget { get; set; }
        public string Description { get; set; } = string.Empty;
        public int? AcceptedByContractorId { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        public void Validate()
        {
            if (CustomerId <= 0)
                throw new ArgumentException("CustomerId must be a positive integer.", nameof(CustomerId));
            if (StartDate == default)
                throw new ArgumentException("StartDate is required.", nameof(StartDate));
            if (DueDate == default)
                throw new ArgumentException("DueDate is required.", nameof(DueDate));
            if (DueDate <= StartDate)
                throw new ArgumentException("DueDate must be after StartDate.", nameof(DueDate));
            if (Budget <= 0)
                throw new ArgumentException("Budget must be a positive amount.", nameof(Budget));
            if (string.IsNullOrWhiteSpace(Description))
                throw new ArgumentException("Description is required and cannot be empty.", nameof(Description));
            if (Description.Length > 2000)
                throw new ArgumentException("Description cannot exceed 2000 characters.", nameof(Description));
        }
    }
}
