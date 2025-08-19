using MedicalSystem.web.Data;
using MedicalSystem.web.Models;
using MedicalSystem.web.ViewModels.DoctorViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace MedicalSystem.web.Controllers
{
    // Controllers/DoctorController.cs
    [Authorize(Roles = "Doctor")]
    public class DoctorController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<ApplicationUser> _userManager;

        public DoctorController(ApplicationDbContext context, UserManager<ApplicationUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        public async Task<IActionResult> Index()
        {
            var doctorId = _userManager.GetUserId(User);

            var model = new DoctorDashboardViewModel
            {
                UpcomingAppointments = await _context.Appointments
                    .Include(a => a.Patient)
                    .Where(a => a.DoctorId == doctorId && a.AppointmentDate >= DateTime.Now)
                    .OrderBy(a => a.AppointmentDate)
                    .Take(5)
                    .ToListAsync(),

                RecentPatients = await _context.MedicalRecords
                    .Include(mr => mr.Patient)
                    .Where(mr => mr.DoctorId == doctorId)
                    .GroupBy(mr => mr.Patient)
                    .Select(g => g.Key)
                    .Take(5)
                    .ToListAsync()
            };

            return View(model);
        }

        public async Task<IActionResult> Appointments()
        {
            var doctorId = _userManager.GetUserId(User);

            var appointments = await _context.Appointments
                .Include(a => a.Patient)
                .Where(a => a.DoctorId == doctorId)
                .OrderByDescending(a => a.AppointmentDate)
                .ToListAsync();

            return View(appointments);
        }

        [HttpPost]
        public async Task<IActionResult> CompleteAppointment(int id)
        {
            var appointment = await _context.Appointments.FindAsync(id);
            if (appointment == null)
            {
                return NotFound();
            }

            appointment.Status = "Completed";
            await _context.SaveChangesAsync();

            return RedirectToAction("Appointments");
        }



        public async Task<IActionResult> Patients()
        {
            var doctorId = _userManager.GetUserId(User);

            var patients = await _context.MedicalRecords
                .Include(mr => mr.Patient)
                .Where(mr => mr.DoctorId == doctorId)
                .GroupBy(mr => mr.Patient)
                .Select(g => g.Key)
                .ToListAsync();

            return View(patients);
        }

        [HttpGet]
        public async Task<IActionResult> PatientDetails(string id)
        {
            var doctorId = _userManager.GetUserId(User);

            var patient = await _userManager.FindByIdAsync(id);
            if (patient == null)
            {
                return NotFound();
            }

            var records = await _context.MedicalRecords
                .Where(mr => mr.PatientId == id && mr.DoctorId == doctorId)
                .OrderByDescending(mr => mr.RecordDate)
                .ToListAsync();

            var model = new PatientDetailsViewModel
            {
                Patient = patient,
                MedicalRecords = records
            };

            return View(model);
        }

        [HttpGet]
        public IActionResult AddMedicalRecord(string patientId)
        {
            var model = new MedicalRecordViewModel
            {
                PatientId = patientId,
                RecordDate = DateTime.Now
            };

            return View(model);
        }

        [HttpPost]
        public async Task<IActionResult> AddMedicalRecord(MedicalRecordViewModel model)
        {
            if (ModelState.IsValid)
            {
                var doctorId = _userManager.GetUserId(User);

                var record = new MedicalRecord
                {
                    PatientId = model.PatientId,
                    DoctorId = doctorId,
                    RecordDate = model.RecordDate,
                    Diagnosis = model.Diagnosis,
                    Treatment = model.Treatment,
                    Notes = model.Notes
                };

                _context.MedicalRecords.Add(record);
                await _context.SaveChangesAsync();

                return RedirectToAction("PatientDetails", new { id = model.PatientId });
            }

            return View(model);
        }
    }
}
