


using System.ComponentModel.DataAnnotations;

public class CreateEmployeeDto
{
    [Required(ErrorMessage = "Name is required")]
    [StringLength(100, MinimumLength = 2, ErrorMessage = "Name must be between 2 and 100 charaters")]
    public string Name { get; set; } = string.Empty;


    [Required(ErrorMessage = "Email is required")]
    [EmailAddress(ErrorMessage = "Invalid email format")]
    [StringLength(255, ErrorMessage = "Email cannot exceed 255 characters")]
    public string Email { get; set; } = string.Empty;


    [Phone(ErrorMessage = "Invalid phone number format")]
    [StringLength(12, ErrorMessage = "Phone cannot exceed 12 characters")]
    public string? Phone { get; set; }


    [Range(0, 999999.99, ErrorMessage = "Salary must be between 0 and 999999.99")]
    public decimal Salary { get; set; } = 0.0m;

}