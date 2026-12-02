using System.ComponentModel.DataAnnotations;

namespace StudentRecordSystem.Models;

public class Student
{
    [Required(ErrorMessage = "Student ID is required.")]
    [StringLength(20, ErrorMessage = "Student ID must be at most 20 characters.")]
    [Display(Name = "Student ID")]
    public string StudentId { get; set; } = "";

    [Required(ErrorMessage = "Full name is required.")]
    [StringLength(100, ErrorMessage = "Full name must be at most 100 characters.")]
    [Display(Name = "Full Name")]
    public string FullName { get; set; } = "";

    public string? Gender { get; set; }

    [DataType(DataType.Date)]
    [DisplayFormat(DataFormatString = "{0:yyyy-MM-dd}", ApplyFormatInEditMode = true)]
    [Display(Name = "Date of Birth")]
    public DateTime? DateOfBirth { get; set; }

    [RegularExpression(@"^\d{10}$", ErrorMessage = "Telephone must be exactly 10 digits.")]
    public string? Telephone { get; set; }

    [EmailAddress(ErrorMessage = "Please enter a valid email address.")]
    public string? Email { get; set; }

    [Display(Name = "Course")]
    public int? CourseId { get; set; }

    // Filled by the JOIN query, used only for display
    public string? CourseName { get; set; }
}