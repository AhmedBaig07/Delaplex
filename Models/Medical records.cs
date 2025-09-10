namespace Delaplex.Models
{
    public class Medical_records
    {
        public int Id { get; set; }
        public required string PatientName { get; set; }
        public required DateTime DateOfVisit { get; set; }
        public required string DoctorName { get; set; }
        public required string Diagnosis { get; set; }
        public required string Treatment { get; set; }
        public required string Prescription { get; set; }
    }
    
    }

