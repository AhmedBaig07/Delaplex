namespace Delaplex.Models
{
    public class Appointments
    {
        public int Id { get; set; }
        public required string PatientName { get; set; }
        public required DateTime AppointmentDate { get; set; }
        public required string AppointmentTime { get; set; }
        public required string DoctorName { get; set; }
        public required string ReasonForVisit { get; set; }
        public required string Status { get; set; }
    }
    
    }

