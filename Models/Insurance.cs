namespace Delaplex.Models
{
    public class Insurance
    {
        public int Id { get; set; }
        public required string PatientName { get; set; }
        public required string InsuranceProvider { get; set; }
        public required string PolicyNumber { get; set; }
        public required DateTime ExpirationDate { get; set; }
        public required string CoverageDetails { get; set; }
    }
    
    }

