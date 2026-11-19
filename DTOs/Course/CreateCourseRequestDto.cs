
using System.ComponentModel.DataAnnotations;

namespace TrainingCenterManagement.API.DTOs.Courses;

public class CreateCourseRequestDto
{
    [Required]
    [StringLength(100, MinimumLength = 3)]
    public string Name { get; set; } = string.Empty;

    [Range(1, int.MaxValue)]
    public int Capacity { get; set; }
}
