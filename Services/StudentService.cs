using TrainingCenterManagement.API.Data;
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

    public List<StudentResponseDto> GetAll()
    {
        return _dataStore.Students
            .Select(student => MapToResponse(student))
            .ToList();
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