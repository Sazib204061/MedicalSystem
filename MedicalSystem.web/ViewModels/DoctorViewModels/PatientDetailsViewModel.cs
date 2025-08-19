using MedicalSystem.web.Models;

namespace MedicalSystem.web.ViewModels.DoctorViewModels
{
    public class PatientDetailsViewModel
    {
        public ApplicationUser Patient { get; set; }
        public IList<MedicalRecord> MedicalRecords { get; set; }
    }
}
