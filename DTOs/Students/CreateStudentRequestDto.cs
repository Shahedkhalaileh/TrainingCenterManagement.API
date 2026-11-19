using System.ComponentModel.DataAnnotations;

namespace TrainingCenterManagement.API.DTOs.Students;

public class CreateStudentRequestDto
{
    [Required]
    [StringLength(100, MinimumLength = 3)]
    public string FullName { get; set; } = string.Empty;

    [Required]
    [EmailAddress]
    public string Email { get; set; } = string.Empty;

    [Range(16, 100)]
    public int Age { get; set; }
}