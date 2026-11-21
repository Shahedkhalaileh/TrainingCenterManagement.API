
namespace TrainingCenterManagement.API.DTOs.Enrollments;

public enum EnrollmentError
{
    None,
    StudentNotFound,
    CourseNotFound,
    AlreadyEnrolled,
    EnrollmentNotFound,
    CannotCancelFinishedEnrollment
}

public class EnrollmentOperationResult
{
    public bool Success { get; set; }
    public EnrollmentError Error { get; set; }
    public EnrollmentResponseDto? Enrollment { get; set; }

    public static EnrollmentOperationResult Succeeded(
        EnrollmentResponseDto enrollment)
    {
        return new EnrollmentOperationResult
        {
            Success = true,
            Error = EnrollmentError.None,
            Enrollment = enrollment
        };
    }

    public static EnrollmentOperationResult Failed(
        EnrollmentError error)
    {
        return new EnrollmentOperationResult
        {
            Success = false,
            Error = error
        };
    }
}
