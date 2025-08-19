using MedicalSystem.web.Data;
using MedicalSystem.web.Models;
using MedicalSystem.web.ViewModels.PatientViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace MedicalSystem.web.Controllers
{
    // Controllers/PatientController.cs
    [Authorize(Roles = "Patient")]
    public class PatientController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<ApplicationUser> _userManager;

        public PatientController(ApplicationDbContext context, UserManager<ApplicationUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        public async Task<IActionResult> Index()
        {
            var patientId = _userManager.GetUserId(User);

            var model = new PatientDashboardViewModel
            {
                UpcomingAppointments = await _context.Appointments
                    .Include(a => a.Doctor)
                    .Where(a => a.PatientId == patientId && a.AppointmentDate >= DateTime.Now)
                    .OrderBy(a => a.AppointmentDate)
                    .Take(3)
                    .ToListAsync(),

                RecentRecords = await _context.MedicalRecords
                    .Include(mr => mr.Doctor)
                    .Where(mr => mr.PatientId == patientId)
                    .OrderByDescending(mr => mr.RecordDate)
                    .Take(3)
                    .ToListAsync()
            };

            return View(model);
        }

        public async Task<IActionResult> MedicalRecords()
        {
            var patientId = _userManager.GetUserId(User);

            var records = await _context.MedicalRecords
                .Include(mr => mr.Doctor)
                .Where(mr => mr.PatientId == patientId)
                .OrderByDescending(mr => mr.RecordDate)
                .ToListAsync();

            return View(records);
        }

        public async Task<IActionResult> Appointments()
        {
            var patientId = _userManager.GetUserId(User);

            var appointments = await _context.Appointments
                .Include(a => a.Doctor)
                .Where(a => a.PatientId == patientId)
                .OrderByDescending(a => a.AppointmentDate)
                .ToListAsync();

            return View(appointments);
        }

        [HttpGet]
        public async Task<IActionResult> BookAppointment()
        {
            var doctors = await _userManager.GetUsersInRoleAsync("Doctor");

            var model = new AppointmentViewModel
            {
                Doctors = doctors.Select(d => new SelectListItem
                {
                    Value = d.Id,
                    Text = $"Dr. {d.FirstName} {d.LastName} ({d.Specialization})"
                }).ToList(),

                AppointmentDate = DateTime.Now.AddDays(1).Date
            };

            // Also populate ViewBag for the doctor list display
            ViewBag.DoctorsList = doctors;

            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> BookAppointment(AppointmentViewModel model)
        {
            if (ModelState.IsValid)
            {
                var patientId = _userManager.GetUserId(User);

                var appointment = new Appointment
                {
                    PatientId = patientId,
                    DoctorId = model.DoctorId,
                    AppointmentDate = model.AppointmentDate,
                    Reason = model.Reason,
                    Status = "Scheduled"
                };

                _context.Appointments.Add(appointment);
                await _context.SaveChangesAsync();

                return RedirectToAction("Appointments");
            }

            // Repopulate doctors if model is invalid
            var doctors = await _userManager.GetUsersInRoleAsync("Doctor");
            model.Doctors = doctors.Select(d => new SelectListItem
            {
                Value = d.Id,
                Text = $"Dr. {d.FirstName} {d.LastName} ({d.Specialization})"
            }).ToList();

            ViewBag.DoctorsList = doctors;

            return View(model);
        }

        [HttpPost]
        public async Task<IActionResult> CancelAppointment(int id)
        {
            var patientId = _userManager.GetUserId(User);

            var appointment = await _context.Appointments
                .FirstOrDefaultAsync(a => a.Id == id && a.PatientId == patientId);

            if (appointment == null)
            {
                return NotFound();
            }

            appointment.Status = "Cancelled";
            await _context.SaveChangesAsync();

            return RedirectToAction("Appointments");
        }
    }
}
