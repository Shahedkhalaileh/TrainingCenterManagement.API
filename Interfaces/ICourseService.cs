
using TrainingCenterManagement.API.DTOs.Common;
using TrainingCenterManagement.API.DTOs.Courses;

namespace TrainingCenterManagement.API.Interfaces;

public interface ICourseService
{
    Task<PagedResponseDto<CourseResponseDto>> GetAll(
        CourseQueryParameters parameters);

    Task<CourseResponseDto?> GetById(int id);

    Task<CourseResponseDto> Create(
        CreateCourseRequestDto request);

    Task<CourseResponseDto?> Update(
        int id,
        UpdateCourseRequestDto request);

    Task<bool> Delete(int id);
}
