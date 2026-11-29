using TrainingCenterManagement.API.DTOs.Students;
using TrainingCenterManagement.API.DTOs.Common;

namespace TrainingCenterManagement.API.Interfaces;

public interface IStudentService
{
    PagedResponseDto<StudentResponseDto> GetAll(
        StudentQueryParameters parameters);
    StudentResponseDto? GetById(int id);

    StudentResponseDto Create(CreateStudentRequestDto request);

    StudentResponseDto? Update(int id, UpdateStudentRequestDto request);

    bool Delete(int id);
}