namespace MarketplaceOutsourcing.Core.Models
{
    public class JobOffer
    {
        public int Id { get; set; }
        public int JobId { get; set; }
        public int ContractorId { get; set; }
        public decimal Price { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        public void Validate()
        {
            if (JobId <= 0)
                throw new ArgumentException("JobId must be a positive integer.", nameof(JobId));
            if (ContractorId <= 0)
                throw new ArgumentException("ContractorId must be a positive integer.", nameof(ContractorId));
            if (Price <= 0)
                throw new ArgumentException("Price must be a positive amount.", nameof(Price));
        }
    }
}
