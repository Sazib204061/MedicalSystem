using Microsoft.AspNetCore.Mvc.Rendering;
using System.ComponentModel.DataAnnotations;

public class AppointmentViewModel
{
    [Required]
    [Display(Name = "Doctor")]
    public string DoctorId { get; set; }

    [Required]
    [DataType(DataType.DateTime)]
    [Display(Name = "Appointment Date")]
    public DateTime AppointmentDate { get; set; }

    [Required]
    public string Reason { get; set; }

    // Initialize with empty list to prevent null reference
    public List<SelectListItem> Doctors { get; set; } = new List<SelectListItem>();
}