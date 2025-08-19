using MedicalSystem.web.Models;

namespace MedicalSystem.web.ViewModels.DoctorViewModels
{
    public class DoctorDashboardViewModel
    {
        public IList<Appointment> UpcomingAppointments { get; set; }
        public IList<ApplicationUser> RecentPatients { get; set; }
    }
}
