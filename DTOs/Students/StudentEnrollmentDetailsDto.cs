namespace TrainingCenterManagement.API.DTOs.Students
{
    public class StudentEnrollmentDetailsDto
    {
        public int EnrollmentId { get; set; }

        public int CourseId { get; set; }

        public string CourseName { get; set; } = string.Empty;

        public string Status { get; set; } = string.Empty;

        public DateTime EnrolledAt { get; set; }
    }

}
