

using System.ComponentModel.DataAnnotations;

public class CourseFormDTO
{
    [Required(ErrorMessage = "Name can not be empty !")]
    [MinLength(3, ErrorMessage = "Full name must be at least 3 characters long")]
    public string fullName { get; set; } = "";

    [Required(ErrorMessage = "Email can not be empty !")]
    [EmailAddress(ErrorMessage = "Please enter a valid email address")]
    public string email { get; set; } = "";

    [Required(ErrorMessage = "Phone number can not be empty !")]
    [RegularExpression(@"^\d{10,12}$",
    ErrorMessage = "Phone number must be 10–12 digits")]
    public string phoneNumber { get; set; } = "";



    [Required (ErrorMessage = "Please select a course")]
    public string course {get; set;} = "";

    public string mode {get; set;} = "online";

    [Required (ErrorMessage = "Please select a start date")]
    public DateTime startDate {get; set;} = DateTime.Now;

    [Required (ErrorMessage = "Notes can not be empty")]
    public string note {get; set;} = "";



     [Range(typeof(bool), "true", "true", ErrorMessage = "You must agree before submitting")]
    public bool agree { get; set; }
}

