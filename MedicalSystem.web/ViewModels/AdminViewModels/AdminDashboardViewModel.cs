using MedicalSystem.web.Models;

namespace MedicalSystem.web.ViewModels.AdminViewModels
{
    public class AdminDashboardViewModel
    {
        public IList<ApplicationUser> TotalPatients { get; set; }
        public IList<ApplicationUser> TotalDoctors { get; set; }
        public IList<Appointment> RecentAppointments { get; set; }
    }

}
