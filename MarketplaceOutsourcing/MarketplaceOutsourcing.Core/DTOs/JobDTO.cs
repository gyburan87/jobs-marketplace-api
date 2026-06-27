namespace MarketplaceOutsourcing.Core.DTOs
{
    public class CreateJobDTO
    {
        public int CustomerId { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime DueDate { get; set; }
        public decimal Budget { get; set; }
        public string Description { get; set; } = string.Empty;
    }

    public class UpdateJobDTO
    {
        public DateTime StartDate { get; set; }
        public DateTime DueDate { get; set; }
        public decimal Budget { get; set; }
        public string Description { get; set; } = string.Empty;
    }

    public class JobDTO
    {
        public int Id { get; set; }
        public int CustomerId { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime DueDate { get; set; }
        public decimal Budget { get; set; }
        public string Description { get; set; } = string.Empty;
        public int? AcceptedByContractorId { get; set; }
        public DateTime CreatedAt { get; set; }
    }
}
