using MedicalSystem.web.Models;

namespace MedicalSystem.web.ViewModels.PatientViewModels
{
    public class PatientDashboardViewModel
    {
        public IList<Appointment> UpcomingAppointments { get; set; }
        public IList<MedicalRecord> RecentRecords { get; set; }
    }
}
