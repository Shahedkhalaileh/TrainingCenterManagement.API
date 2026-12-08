namespace TrainingCenterManagement.API.DTOs.Students
{
    public class StudentDetailsResponseDto
    {
        public int Id { get; set; }

        public string FullName { get; set; } = string.Empty;

        public string Email { get; set; } = string.Empty;

        public int Age { get; set; }

        public List<StudentEnrollmentDetailsDto> Enrollments { get; set; }
            = new();
    }
}
