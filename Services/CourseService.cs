
using TrainingCenterManagement.API.Data;
using TrainingCenterManagement.API.DTOs.Courses;
using TrainingCenterManagement.API.Interfaces;
using TrainingCenterManagement.API.Models;

namespace TrainingCenterManagement.API.Services;

public class CourseService : ICourseService
{
    private readonly InMemoryDataStore _dataStore;

    public CourseService(InMemoryDataStore dataStore)
    {
        _dataStore = dataStore;
    }

    public List<CourseResponseDto> GetAll()
    {
        return _dataStore.Courses
            .Select(course => MapToResponse(course))
            .ToList();
    }

    public CourseResponseDto? GetById(int id)
    {
        var course = _dataStore.Courses
            .FirstOrDefault(c => c.Id == id);

        if (course is null)
            return null;

        return MapToResponse(course);
    }

    public CourseResponseDto Create(CreateCourseRequestDto request)
    {
        var course = new Course
        {
            Id = _dataStore.NextCourseId++,
            Name = request.Name,
            Capacity = request.Capacity
        };

        _dataStore.Courses.Add(course);

        return MapToResponse(course);
    }

    public CourseResponseDto? Update(
        int id,
        UpdateCourseRequestDto request)
    {
        var course = _dataStore.Courses
            .FirstOrDefault(c => c.Id == id);

        if (course is null)
            return null;

        course.Name = request.Name;
        course.Capacity = request.Capacity;

        return MapToResponse(course);
    }

    public bool Delete(int id)
    {
        var course = _dataStore.Courses
            .FirstOrDefault(c => c.Id == id);

        if (course is null)
            return false;

        _dataStore.Courses.Remove(course);

        return true;
    }

    private static CourseResponseDto MapToResponse(Course course)
    {
        return new CourseResponseDto
        {
            Id = course.Id,
            Name = course.Name,
            Capacity = course.Capacity
        };
    }
}
