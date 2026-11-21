
using TrainingCenterManagement.API.Data;
using TrainingCenterManagement.API.DTOs.Enrollments;
using TrainingCenterManagement.API.Interfaces;
using TrainingCenterManagement.API.Models;

namespace TrainingCenterManagement.API.Services;

public class EnrollmentService : IEnrollmentService
{
    private readonly InMemoryDataStore _dataStore;

    public EnrollmentService(InMemoryDataStore dataStore)
    {
        _dataStore = dataStore;
    }

    public List<EnrollmentResponseDto> GetAll()
    {
        return _dataStore.Enrollments
            .Select(enrollment => MapToResponse(enrollment))
            .ToList();
    }

    public EnrollmentResponseDto? GetById(int id)
    {
        var enrollment = _dataStore.Enrollments
            .FirstOrDefault(e => e.Id == id);

        if (enrollment is null)
            return null;

        return MapToResponse(enrollment);
    }

    public EnrollmentOperationResult Register(
        CreateEnrollmentRequestDto request)
    {
        var student = _dataStore.Students
            .FirstOrDefault(s => s.Id == request.StudentId);

        if (student is null)
        {
            return EnrollmentOperationResult.Failed(
                EnrollmentError.StudentNotFound);
        }

        var course = _dataStore.Courses
            .FirstOrDefault(c => c.Id == request.CourseId);

        if (course is null)
        {
            return EnrollmentOperationResult.Failed(
                EnrollmentError.CourseNotFound);
        }

        var existingEnrollment = _dataStore.Enrollments
            .FirstOrDefault(e =>
                e.StudentId == request.StudentId &&
                e.CourseId == request.CourseId &&
                e.Status != EnrollmentStatus.Cancelled);

        if (existingEnrollment is not null)
        {
            return EnrollmentOperationResult.Failed(
                EnrollmentError.AlreadyEnrolled);
        }

        int occupiedSeats = _dataStore.Enrollments.Count(e =>
            e.CourseId == course.Id &&
            (e.Status == EnrollmentStatus.Registered ||
             e.Status == EnrollmentStatus.Paid));

        var status = occupiedSeats < course.Capacity
            ? EnrollmentStatus.Registered
            : EnrollmentStatus.Waiting;

        var enrollment = new Enrollment
        {
            Id = _dataStore.NextEnrollmentId++,
            StudentId = student.Id,
            CourseId = course.Id,
            Status = status,
            EnrolledAt = DateTime.UtcNow
        };

        _dataStore.Enrollments.Add(enrollment);

        return EnrollmentOperationResult.Succeeded(
            MapToResponse(enrollment));
    }

    public EnrollmentOperationResult Cancel(int id)
    {
        var enrollment = _dataStore.Enrollments
            .FirstOrDefault(e => e.Id == id);

        if (enrollment is null)
        {
            return EnrollmentOperationResult.Failed(
                EnrollmentError.EnrollmentNotFound);
        }

        if (enrollment.Status == EnrollmentStatus.Finished)
        {
            return EnrollmentOperationResult.Failed(
                EnrollmentError.CannotCancelFinishedEnrollment);
        }

        bool wasOccupyingSeat =
            enrollment.Status == EnrollmentStatus.Registered ||
            enrollment.Status == EnrollmentStatus.Paid;

        enrollment.Status = EnrollmentStatus.Cancelled;

        if (wasOccupyingSeat)
        {
            var nextWaitingEnrollment = _dataStore.Enrollments
                .Where(e =>
                    e.CourseId == enrollment.CourseId &&
                    e.Status == EnrollmentStatus.Waiting)
                .OrderBy(e => e.EnrolledAt)
                .ThenBy(e => e.Id)
                .FirstOrDefault();

            if (nextWaitingEnrollment is not null)
            {
                nextWaitingEnrollment.Status = EnrollmentStatus.Registered;
            }
        }

        return EnrollmentOperationResult.Succeeded(
            MapToResponse(enrollment));
    }

    private static EnrollmentResponseDto MapToResponse(
        Enrollment enrollment)
    {
        return new EnrollmentResponseDto
        {
            Id = enrollment.Id,
            StudentId = enrollment.StudentId,
            CourseId = enrollment.CourseId,
            Status = enrollment.Status,
            EnrolledAt = enrollment.EnrolledAt
        };
    }
}
