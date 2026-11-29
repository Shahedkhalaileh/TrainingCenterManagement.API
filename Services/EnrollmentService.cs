
using TrainingCenterManagement.API.Data;
using TrainingCenterManagement.API.DTOs.Common;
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

    public PagedResponseDto<EnrollmentResponseDto> GetAll(
        EnrollmentQueryParameters parameters)
    {
        IEnumerable<Enrollment> enrollments = _dataStore.Enrollments;

        // 1. Filter by StudentId.
        if (parameters.StudentId.HasValue)
        {
            enrollments = enrollments.Where(e =>
                e.StudentId == parameters.StudentId.Value);
        }

        // 2. Filter by CourseId.
        if (parameters.CourseId.HasValue)
        {
            enrollments = enrollments.Where(e =>
                e.CourseId == parameters.CourseId.Value);
        }

        // 3. Count filtered records before pagination.
        int totalCount = enrollments.Count();

        bool descending = parameters.SortOrder == "desc";

        // 4. Sorting.
        IOrderedEnumerable<Enrollment> sortedEnrollments =
            parameters.SortBy switch
            {
                "studentid" => descending
                    ? enrollments.OrderByDescending(e => e.StudentId)
                        .ThenBy(e => e.Id)
                    : enrollments.OrderBy(e => e.StudentId)
                        .ThenBy(e => e.Id),

                "courseid" => descending
                    ? enrollments.OrderByDescending(e => e.CourseId)
                        .ThenBy(e => e.Id)
                    : enrollments.OrderBy(e => e.CourseId)
                        .ThenBy(e => e.Id),

                "status" => descending
                    ? enrollments.OrderByDescending(e => e.Status)
                        .ThenBy(e => e.Id)
                    : enrollments.OrderBy(e => e.Status)
                        .ThenBy(e => e.Id),

                "enrolledat" => descending
                    ? enrollments.OrderByDescending(e => e.EnrolledAt)
                        .ThenBy(e => e.Id)
                    : enrollments.OrderBy(e => e.EnrolledAt)
                        .ThenBy(e => e.Id),

                _ => descending
                    ? enrollments.OrderByDescending(e => e.Id)
                    : enrollments.OrderBy(e => e.Id)
            };

        // 5. Pagination.
        int skip = (parameters.Page - 1) * parameters.PageSize;

        var items = sortedEnrollments
            .Skip(skip)
            .Take(parameters.PageSize)
            .Select(MapToResponse)
            .ToList();

        // 6. Return paginated response.
        return new PagedResponseDto<EnrollmentResponseDto>
        {
            Items = items,
            Page = parameters.Page,
            PageSize = parameters.PageSize,
            TotalCount = totalCount
        };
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
