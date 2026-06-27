namespace MarketplaceOutsourcing.Core.DTOs
{
    public class CreateJobOfferDTO
    {
        public int JobId { get; set; }
        public int ContractorId { get; set; }
        public decimal Price { get; set; }
    }

    public class JobOfferDTO
    {
        public int Id { get; set; }
        public int JobId { get; set; }
        public int ContractorId { get; set; }
        public decimal Price { get; set; }
        public DateTime CreatedAt { get; set; }
    }
}
