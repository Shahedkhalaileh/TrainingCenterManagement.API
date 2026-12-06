
using TrainingCenterManagement.API.DTOs.Common;
using TrainingCenterManagement.API.DTOs.Enrollments;

namespace TrainingCenterManagement.API.Interfaces;

public interface IEnrollmentService
{
    Task<PagedResponseDto<EnrollmentResponseDto>> GetAll(
        EnrollmentQueryParameters parameters);

    Task<EnrollmentResponseDto?> GetById(int id);

    Task<EnrollmentOperationResult> Register(
        CreateEnrollmentRequestDto request);

    Task<EnrollmentOperationResult> Cancel(int id);
}
