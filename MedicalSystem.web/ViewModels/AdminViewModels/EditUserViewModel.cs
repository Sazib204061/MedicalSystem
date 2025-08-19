using System.ComponentModel.DataAnnotations;

public class EditUserViewModel
{
    public string Id { get; set; }

    [Required]
    [EmailAddress]
    public string Email { get; set; }

    [Required]
    public string FirstName { get; set; }

    [Required]
    public string LastName { get; set; }

    [Required]
    [DataType(DataType.Date)]
    public DateTime DateOfBirth { get; set; }

    public string Specialization { get; set; }
    public string LicenseNumber { get; set; }
    public string BloodType { get; set; }
    public string Allergies { get; set; }

    // Initialize with empty list to prevent null reference
    public List<string> Roles { get; set; } = new List<string>();

    // This should be the property that binds to the form checkboxes
    public List<string> SelectedRoles { get; set; } = new List<string>();
}