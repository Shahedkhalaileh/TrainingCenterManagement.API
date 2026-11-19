using TrainingCenterManagement.API.DTOs.Students;

namespace TrainingCenterManagement.API.Interfaces;

public interface IStudentService
{
    List<StudentResponseDto> GetAll();

    StudentResponseDto? GetById(int id);

    StudentResponseDto Create(CreateStudentRequestDto request);

    StudentResponseDto? Update(int id, UpdateStudentRequestDto request);

    bool Delete(int id);
}