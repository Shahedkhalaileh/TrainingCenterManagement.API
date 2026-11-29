using TrainingCenterManagement.API.Data;
using TrainingCenterManagement.API.DTOs.Common;
using TrainingCenterManagement.API.DTOs.Students;
using TrainingCenterManagement.API.Interfaces;
using TrainingCenterManagement.API.Models;

namespace TrainingCenterManagement.API.Services;

public class StudentService : IStudentService
{
    private readonly InMemoryDataStore _dataStore;

    public StudentService(InMemoryDataStore dataStore)
    {
        _dataStore = dataStore;
    }


    public PagedResponseDto<StudentResponseDto> GetAll(
        StudentQueryParameters parameters)
    {
        IEnumerable<Student> students = _dataStore.Students;

        // 1. Filtering: Search by name or email.
        if (!string.IsNullOrWhiteSpace(parameters.SearchTerm))
        {
            var searchTerm = parameters.SearchTerm.Trim();

            students = students.Where(student =>
                student.FullName.Contains(
                    searchTerm,
                    StringComparison.OrdinalIgnoreCase) ||
                student.Email.Contains(
                    searchTerm,
                    StringComparison.OrdinalIgnoreCase));
        }

        // 2. Filtering: Exact age.
        if (parameters.Age.HasValue)
        {
            students = students.Where(student =>
                student.Age == parameters.Age.Value);
        }

        // 3. Count the filtered records before pagination.
        int totalCount = students.Count();

        bool descending = parameters.SortOrder == "desc";

        // 4. Sorting.
        IOrderedEnumerable<Student> sortedStudents =
            parameters.SortBy switch
            {
                "fullname" => descending
                    ? students.OrderByDescending(s => s.FullName)
                        .ThenBy(s => s.Id)
                    : students.OrderBy(s => s.FullName)
                        .ThenBy(s => s.Id),

                "email" => descending
                    ? students.OrderByDescending(s => s.Email)
                        .ThenBy(s => s.Id)
                    : students.OrderBy(s => s.Email)
                        .ThenBy(s => s.Id),

                "age" => descending
                    ? students.OrderByDescending(s => s.Age)
                        .ThenBy(s => s.Id)
                    : students.OrderBy(s => s.Age)
                        .ThenBy(s => s.Id),

                _ => descending
                    ? students.OrderByDescending(s => s.Id)
                    : students.OrderBy(s => s.Id)
            };

        // 5. Pagination.
        int skip = (parameters.Page - 1) * parameters.PageSize;

        var items = sortedStudents
            .Skip(skip)
            .Take(parameters.PageSize)
            .Select(MapToResponse)
            .ToList();

        // 6. Return paginated response.
        return new PagedResponseDto<StudentResponseDto>
        {
            Items = items,
            Page = parameters.Page,
            PageSize = parameters.PageSize,
            TotalCount = totalCount
        };
    }


    public StudentResponseDto? GetById(int id)
    {
        var student = _dataStore.Students
            .FirstOrDefault(s => s.Id == id);

        if (student is null)
            return null;

        return MapToResponse(student);
    }

    public StudentResponseDto Create(CreateStudentRequestDto request)
    {
        // Check for duplicate email.
        bool emailExists = _dataStore.Students
            .Any(s => s.Email.Equals(
                request.Email,
                StringComparison.OrdinalIgnoreCase));

        if (emailExists)
            throw new InvalidOperationException(
                $"A student with the email '{request.Email}' already exists.");

        var student = new Student
        {
            Id = _dataStore.NextStudentId++,
            FullName = request.FullName,
            Email = request.Email,
            Age = request.Age
        };

        _dataStore.Students.Add(student);

        return MapToResponse(student);
    }

    public StudentResponseDto? Update(
        int id,
        UpdateStudentRequestDto request)
    {
        var student = _dataStore.Students
            .FirstOrDefault(s => s.Id == id);

        if (student is null)
            return null;

        // Check for duplicate email (exclude current student).
        bool emailTaken = _dataStore.Students
            .Any(s => s.Id != id &&
                      s.Email.Equals(
                          request.Email,
                          StringComparison.OrdinalIgnoreCase));

        if (emailTaken)
            throw new InvalidOperationException(
                $"The email '{request.Email}' is already used by another student.");

        student.FullName = request.FullName;
        student.Email = request.Email;
        student.Age = request.Age;

        return MapToResponse(student);
    }

    public bool Delete(int id)
    {
        var student = _dataStore.Students
            .FirstOrDefault(s => s.Id == id);

        if (student is null)
            return false;

        // Remove all enrollments associated with this student (cascade delete).
        var relatedEnrollments = _dataStore.Enrollments
            .Where(e => e.StudentId == id)
            .ToList();

        foreach (var enrollment in relatedEnrollments)
            _dataStore.Enrollments.Remove(enrollment);

        _dataStore.Students.Remove(student);

        return true;
    }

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
}