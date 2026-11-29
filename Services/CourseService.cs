
using TrainingCenterManagement.API.Data;
using TrainingCenterManagement.API.DTOs.Common;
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


    public PagedResponseDto<CourseResponseDto> GetAll(
        CourseQueryParameters parameters)
    {
        IEnumerable<Course> courses = _dataStore.Courses;

        // 1. Search by course name.
        if (!string.IsNullOrWhiteSpace(parameters.SearchTerm))
        {
            var searchTerm = parameters.SearchTerm.Trim();

            courses = courses.Where(course =>
                course.Name.Contains(
                    searchTerm,
                    StringComparison.OrdinalIgnoreCase));
        }

        // 2. Filter by exact capacity.
        if (parameters.Capacity.HasValue)
        {
            courses = courses.Where(course =>
                course.Capacity == parameters.Capacity.Value);
        }

        // 3. Count filtered courses.
        int totalCount = courses.Count();

        bool descending = parameters.SortOrder == "desc";

        // 4. Sorting.
        IOrderedEnumerable<Course> sortedCourses =
            parameters.SortBy switch
            {
                "name" => descending
                    ? courses.OrderByDescending(c => c.Name)
                        .ThenBy(c => c.Id)
                    : courses.OrderBy(c => c.Name)
                        .ThenBy(c => c.Id),

                "capacity" => descending
                    ? courses.OrderByDescending(c => c.Capacity)
                        .ThenBy(c => c.Id)
                    : courses.OrderBy(c => c.Capacity)
                        .ThenBy(c => c.Id),

                _ => descending
                    ? courses.OrderByDescending(c => c.Id)
                    : courses.OrderBy(c => c.Id)
            };

        // 5. Pagination.
        int skip = (parameters.Page - 1) * parameters.PageSize;

        var items = sortedCourses
            .Skip(skip)
            .Take(parameters.PageSize)
            .Select(MapToResponse)
            .ToList();

        // 6. Return paginated response.
        return new PagedResponseDto<CourseResponseDto>
        {
            Items = items,
            Page = parameters.Page,
            PageSize = parameters.PageSize,
            TotalCount = totalCount
        };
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

        // Remove all enrollments associated with this course (cascade delete).
        var relatedEnrollments = _dataStore.Enrollments
            .Where(e => e.CourseId == id)
            .ToList();

        foreach (var enrollment in relatedEnrollments)
            _dataStore.Enrollments.Remove(enrollment);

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
