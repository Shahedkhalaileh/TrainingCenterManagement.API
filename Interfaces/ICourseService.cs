
using TrainingCenterManagement.API.DTOs.Courses;
using TrainingCenterManagement.API.DTOs.Common;
namespace TrainingCenterManagement.API.Interfaces;

public interface ICourseService
{
    PagedResponseDto<CourseResponseDto> GetAll(
        CourseQueryParameters parameters);
    CourseResponseDto? GetById(int id);

    CourseResponseDto Create(CreateCourseRequestDto request);

    CourseResponseDto? Update(int id, UpdateCourseRequestDto request);

    bool Delete(int id);
}
