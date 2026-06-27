namespace MarketplaceOutsourcing.Core.DTOs
{
    public class CreateContractorDTO
    {
        public string Name { get; set; } = string.Empty;
        public double Rating { get; set; }
    }

    public class ContractorDTO
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public double Rating { get; set; }
        public DateTime CreatedAt { get; set; }
    }
}
