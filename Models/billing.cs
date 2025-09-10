namespace Delaplex.Models
{
    public class Billing
    {
        public int Id { get; set; }
        public required string PatientName { get; set; }
        public required DateTime BillingDate { get; set; }
        public required decimal Amount { get; set; }
        public required string PaymentMethod { get; set; }
        public required string Status { get; set; }
    }
    
 }
