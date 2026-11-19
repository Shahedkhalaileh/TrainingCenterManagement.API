using TrainingCenterManagement.API.Models;

namespace TrainingCenterManagement.API.Data;

public class InMemoryDataStore
{
    public List<Student> Students { get; } = new();

    public List<Course> Courses { get; } = new();

    public List<Enrollment> Enrollments { get; } = new();

    public int NextStudentId { get; set; } = 1;

    public int NextCourseId { get; set; } = 1;

    public int NextEnrollmentId { get; set; } = 1;
}