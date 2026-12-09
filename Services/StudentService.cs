
using Microsoft.EntityFrameworkCore;
using TrainingCenterManagement.API.Data;
using TrainingCenterManagement.API.DTOs.Common;
using TrainingCenterManagement.API.DTOs.Students;
using TrainingCenterManagement.API.Exceptions;
using TrainingCenterManagement.API.Interfaces;
using TrainingCenterManagement.API.Models;

namespace TrainingCenterManagement.API.Services;

public class StudentService : IStudentService
{
    private readonly TrainingCenterDbContext _context;

    public StudentService(TrainingCenterDbContext context)
    {
        _context = context;
    }

    // READ: Get all students with filtering, sorting, and pagination.
    public async Task<PagedResponseDto<StudentResponseDto>> GetAll(
        StudentQueryParameters parameters)
    {
        IQueryable<Student> query = _context.Students;

        // 1. Filtering: Search by name or email.
        if (!string.IsNullOrWhiteSpace(parameters.SearchTerm))
        {
            var searchTerm = parameters.SearchTerm.Trim();

            query = query.Where(student =>
                student.FullName.Contains(searchTerm) ||
                student.Email.Contains(searchTerm));
        }

        // 2. Filtering: Exact age.
        if (parameters.Age.HasValue)
        {
            query = query.Where(student =>
                student.Age == parameters.Age.Value);
        }

        // 3. Count filtered records before pagination.
        int totalCount = await query.CountAsync();

        bool descending = parameters.SortOrder == "desc";

        // 4. Sorting.
        IOrderedQueryable<Student> sortedStudents =
            parameters.SortBy switch
            {
                "fullname" => descending
                    ? query.OrderByDescending(s => s.FullName)
                        .ThenBy(s => s.Id)
                    : query.OrderBy(s => s.FullName)
                        .ThenBy(s => s.Id),

                "email" => descending
                    ? query.OrderByDescending(s => s.Email)
                        .ThenBy(s => s.Id)
                    : query.OrderBy(s => s.Email)
                        .ThenBy(s => s.Id),

                "age" => descending
                    ? query.OrderByDescending(s => s.Age)
                        .ThenBy(s => s.Id)
                    : query.OrderBy(s => s.Age)
                        .ThenBy(s => s.Id),

                _ => descending
                    ? query.OrderByDescending(s => s.Id)
                    : query.OrderBy(s => s.Id)
            };

        // 5. Pagination.
        int skip = (parameters.Page - 1) * parameters.PageSize;

        var items = await sortedStudents
            .Skip(skip)
            .Take(parameters.PageSize)
            .Select(student => new StudentResponseDto
            {
                Id = student.Id,
                FullName = student.FullName,
                Email = student.Email,
                Age = student.Age
            })
            .ToListAsync();

        // 6. Return paginated response.
        return new PagedResponseDto<StudentResponseDto>
        {
            Items = items,
            Page = parameters.Page,
            PageSize = parameters.PageSize,
            TotalCount = totalCount
        };
    }

    // READ: Get one student by primary key.
    public async Task<StudentResponseDto?> GetById(int id)
    {
        var student = await _context.Students.FindAsync(id);

        if (student is null)
        {
            return null;
        }

        return MapToResponse(student);
    }

    // CREATE: Add a new student.
    public async Task<StudentResponseDto> Create(
        CreateStudentRequestDto request)
    {
        var email = request.Email.Trim();

        // Check for duplicate email.
        bool emailExists = await _context.Students
            .AnyAsync(s => s.Email == email);

        if (emailExists)
        {
            throw new ConflictException(
                $"A student with the email '{email}' already exists.");
        }

        var student = new Student
        {
            FullName = request.FullName.Trim(),
            Email = email,
            Age = request.Age
        };

        _context.Students.Add(student);

        await _context.SaveChangesAsync();

        return MapToResponse(student);
    }

    // UPDATE: Modify an existing student.
    public async Task<StudentResponseDto?> Update(
        int id,
        UpdateStudentRequestDto request)
    {
        var student = await _context.Students.FindAsync(id);

        if (student is null)
        {
            return null;
        }

        var email = request.Email.Trim();

        // Check for duplicate email, excluding the current student.
        bool emailTaken = await _context.Students
            .AnyAsync(s => s.Id != id && s.Email == email);

        if (emailTaken)
        {
            throw new ConflictException(
                $"The email '{email}' is already used by another student.");
        }

        student.FullName = request.FullName.Trim();
        student.Email = email;
        student.Age = request.Age;

        await _context.SaveChangesAsync();

        return MapToResponse(student);
    }

    // DELETE: Remove a student if there are no related enrollments.
    public async Task<bool> Delete(int id)
    {
        var student = await _context.Students.FindAsync(id);

        if (student is null)
        {
            return false;
        }

        // Preserve enrollment history.
        bool hasEnrollments = await _context.Enrollments
            .AnyAsync(e => e.StudentId == id);

        if (hasEnrollments)
        {
            throw new ConflictException(
                "This student cannot be deleted because enrollment records exist.");
        }

        _context.Students.Remove(student);

        await _context.SaveChangesAsync();

        return true;
    }

    // Map Entity to Response DTO.
    private static StudentResponseDto MapToResponse(Student student)
    {
        return new StudentResponseDto
        {
            Id = student.Id,
            FullName = student.FullName,
            Email = student.Email,
            Age = student.Age
        };
    }


    public async Task<StudentDetailsResponseDto?> GetDetailsAsync(int id)
    {
        var student = await _context.Students
             .AsNoTracking()
            .Include(s => s.Enrollments)
                .ThenInclude(e => e.Course)
            .FirstOrDefaultAsync(s => s.Id == id);

        if (student is null)
        {
            return null;
        }

        return new StudentDetailsResponseDto
        {
            Id = student.Id,
            FullName = student.FullName,
            Email = student.Email,
            Age = student.Age,

            Enrollments = student.Enrollments
                .OrderBy(e => e.EnrolledAt)
                .Select(e => new StudentEnrollmentDetailsDto
                {
                    EnrollmentId = e.Id,
                    CourseId = e.CourseId,
                    CourseName = e.Course.Name,
                    Status = e.Status.ToString(),
                    EnrolledAt = e.EnrolledAt
                })
                .ToList()
        };
    }

}
