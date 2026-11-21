
using TrainingCenterManagement.API.Models;

namespace TrainingCenterManagement.API.DTOs.Enrollments;

public class EnrollmentResponseDto
{
    public int Id { get; set; }
    public int StudentId { get; set; }
    public int CourseId { get; set; }
    public EnrollmentStatus Status { get; set; }
    public DateTime EnrolledAt { get; set; }
}
