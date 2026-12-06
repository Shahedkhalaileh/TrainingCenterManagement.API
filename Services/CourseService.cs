
using Microsoft.EntityFrameworkCore;
using TrainingCenterManagement.API.Data;
using TrainingCenterManagement.API.DTOs.Common;
using TrainingCenterManagement.API.DTOs.Courses;
using TrainingCenterManagement.API.Exceptions;
using TrainingCenterManagement.API.Interfaces;
using TrainingCenterManagement.API.Models;

namespace TrainingCenterManagement.API.Services;

public class CourseService : ICourseService
{
    private readonly TrainingCenterDbContext _context;

    public CourseService(TrainingCenterDbContext context)
    {
        _context = context;
    }

    public async Task<PagedResponseDto<CourseResponseDto>> GetAll(
        CourseQueryParameters parameters)
    {
        IQueryable<Course> query = _context.Courses;

        // 1. Search by course name.
        if (!string.IsNullOrWhiteSpace(parameters.SearchTerm))
        {
            var searchTerm = parameters.SearchTerm.Trim();

            query = query.Where(course =>
                course.Name.Contains(searchTerm));
        }

        // 2. Filter by exact capacity.
        if (parameters.Capacity.HasValue)
        {
            query = query.Where(course =>
                course.Capacity == parameters.Capacity.Value);
        }

        // 3. Count filtered courses.
        int totalCount = await query.CountAsync();

        bool descending = parameters.SortOrder == "desc";

        // 4. Sorting.
        IOrderedQueryable<Course> sortedCourses =
            parameters.SortBy switch
            {
                "name" => descending
                    ? query.OrderByDescending(c => c.Name)
                        .ThenBy(c => c.Id)
                    : query.OrderBy(c => c.Name)
                        .ThenBy(c => c.Id),

                "capacity" => descending
                    ? query.OrderByDescending(c => c.Capacity)
                        .ThenBy(c => c.Id)
                    : query.OrderBy(c => c.Capacity)
                        .ThenBy(c => c.Id),

                _ => descending
                    ? query.OrderByDescending(c => c.Id)
                    : query.OrderBy(c => c.Id)
            };

        // 5. Pagination.
        int skip = (parameters.Page - 1) * parameters.PageSize;

        var items = await sortedCourses
            .Skip(skip)
            .Take(parameters.PageSize)
            .Select(course => new CourseResponseDto
            {
                Id = course.Id,
                Name = course.Name,
                Capacity = course.Capacity
            })
            .ToListAsync();

        // 6. Return paginated response.
        return new PagedResponseDto<CourseResponseDto>
        {
            Items = items,
            Page = parameters.Page,
            PageSize = parameters.PageSize,
            TotalCount = totalCount
        };
    }

    public async Task<CourseResponseDto?> GetById(int id)
    {
        var course = await _context.Courses.FindAsync(id);

        if (course is null)
            return null;

        return MapToResponse(course);
    }

    public async Task<CourseResponseDto> Create(
        CreateCourseRequestDto request)
    {
        var course = new Course
        {
            Name = request.Name.Trim(),
            Capacity = request.Capacity
        };

        _context.Courses.Add(course);

        await _context.SaveChangesAsync();

        return MapToResponse(course);
    }

    public async Task<CourseResponseDto?> Update(
        int id,
        UpdateCourseRequestDto request)
    {
        var course = await _context.Courses.FindAsync(id);

        if (course is null)
            return null;

        course.Name = request.Name.Trim();
        course.Capacity = request.Capacity;

        await _context.SaveChangesAsync();

        return MapToResponse(course);
    }

    public async Task<bool> Delete(int id)
    {
        var course = await _context.Courses.FindAsync(id);

        if (course is null)
            return false;

        bool hasEnrollments = await _context.Enrollments
            .AnyAsync(e => e.CourseId == id);

        if (hasEnrollments)
        {
            throw new ConflictException(
                "This course cannot be deleted because enrollment records exist.");
        }

        _context.Courses.Remove(course);

        await _context.SaveChangesAsync();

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
