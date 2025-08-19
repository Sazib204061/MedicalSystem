using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Identity;

namespace MedicalSystem.web.Models
{
    public class ApplicationUser : IdentityUser
    {
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public DateTime DateOfBirth { get; set; }

        // Doctor-specific fields
        public string? Specialization { get; set; }
        public string? LicenseNumber { get; set; }

        // Patient-specific fields
        public string? BloodType { get; set; }
        public string? Allergies { get; set; }
    }
}
