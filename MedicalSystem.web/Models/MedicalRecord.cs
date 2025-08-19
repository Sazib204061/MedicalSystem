using System.ComponentModel.DataAnnotations;

namespace MedicalSystem.web.Models
{
    public class MedicalRecord
    {
        public int Id { get; set; }
        public string PatientId { get; set; }
        public ApplicationUser Patient { get; set; }
        public string? DoctorId { get; set; }
        public ApplicationUser? Doctor { get; set; }
        public DateTime RecordDate { get; set; }
        public string Diagnosis { get; set; }
        public string? Treatment { get; set; }
        public string? Notes { get; set; }
    }
}
