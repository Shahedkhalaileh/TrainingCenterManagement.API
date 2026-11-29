
using TrainingCenterManagement.API.DTOs.Common;
using TrainingCenterManagement.API.DTOs.Enrollments;

namespace TrainingCenterManagement.API.Interfaces;

public interface IEnrollmentService
{
    PagedResponseDto<EnrollmentResponseDto> GetAll(
        EnrollmentQueryParameters parameters);

    EnrollmentResponseDto? GetById(int id);

    EnrollmentOperationResult Register(
        CreateEnrollmentRequestDto request);

    EnrollmentOperationResult Cancel(int id);
}
