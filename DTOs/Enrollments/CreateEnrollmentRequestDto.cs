
using System.ComponentModel.DataAnnotations;

namespace TrainingCenterManagement.API.DTOs.Enrollments;

public class CreateEnrollmentRequestDto
{
    [Range(1, int.MaxValue)]
    public int StudentId { get; set; }

    [Range(1, int.MaxValue)]
    public int CourseId { get; set; }
}
