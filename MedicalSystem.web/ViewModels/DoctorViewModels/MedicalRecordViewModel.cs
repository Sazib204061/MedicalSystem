using System.ComponentModel.DataAnnotations;

namespace MedicalSystem.web.ViewModels.DoctorViewModels
{
    public class MedicalRecordViewModel
    {
        public string PatientId { get; set; }

        [Required]
        [DataType(DataType.DateTime)]
        public DateTime RecordDate { get; set; }

        [Required]
        public string Diagnosis { get; set; }

        public string? Treatment { get; set; }
        public string? Notes { get; set; }
    }
}
