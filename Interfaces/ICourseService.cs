
using TrainingCenterManagement.API.DTOs.Courses;

namespace TrainingCenterManagement.API.Interfaces;

public interface ICourseService
{
    List<CourseResponseDto> GetAll();

    CourseResponseDto? GetById(int id);

    CourseResponseDto Create(CreateCourseRequestDto request);

    CourseResponseDto? Update(int id, UpdateCourseRequestDto request);

    bool Delete(int id);
}
