using TrainingCenterManagement.API.DTOs.Students;
using TrainingCenterManagement.API.DTOs.Common;

namespace TrainingCenterManagement.API.Interfaces;

public interface IStudentService
{
    Task<PagedResponseDto<StudentResponseDto>> GetAll(
          StudentQueryParameters parameters);

    Task<StudentResponseDto?> GetById(int id);

    Task<StudentResponseDto> Create(
        CreateStudentRequestDto request);

    Task<StudentResponseDto?> Update(
        int id,
        UpdateStudentRequestDto request);

    Task<bool> Delete(int id);

    Task<StudentDetailsResponseDto?> GetDetailsAsync(int id);
}