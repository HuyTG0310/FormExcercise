

using System.ComponentModel.DataAnnotations;

public class CustomerFormDTO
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

    [Required(ErrorMessage = "Address number can not be empty !")]
    public string address { get; set; } = "";


    [MinLength(10, ErrorMessage = "Message must be at least 10 characters long")]
    public string message { get; set; } = "";

    [Required(ErrorMessage = "Please select a service!")]
    public string service { get; set; } = "";

    [Range(typeof(bool), "true", "true", ErrorMessage = "You must agree before submitting")]
    public bool agree { get; set; }
}


//MinLength, MaxLength đếm số lượng ký tự
//Range dùng cho int double như tuổi chứ ko dùng cho 10-12 số được