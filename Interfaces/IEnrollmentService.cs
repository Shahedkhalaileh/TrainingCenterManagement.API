
using TrainingCenterManagement.API.DTOs.Enrollments;

namespace TrainingCenterManagement.API.Interfaces;

public interface IEnrollmentService
{
    List<EnrollmentResponseDto> GetAll();

    EnrollmentResponseDto? GetById(int id);

    EnrollmentOperationResult Register(
        CreateEnrollmentRequestDto request);

    EnrollmentOperationResult Cancel(int id);
}
