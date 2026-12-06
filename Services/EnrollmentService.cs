
using System.Data;
using Microsoft.EntityFrameworkCore;
using TrainingCenterManagement.API.Data;
using TrainingCenterManagement.API.DTOs.Common;
using TrainingCenterManagement.API.DTOs.Enrollments;
using TrainingCenterManagement.API.Interfaces;
using TrainingCenterManagement.API.Models;

namespace TrainingCenterManagement.API.Services;

public class EnrollmentService : IEnrollmentService
{
    private readonly TrainingCenterDbContext _context;

    public EnrollmentService(TrainingCenterDbContext context)
    {
        _context = context;
    }

    public async Task<PagedResponseDto<EnrollmentResponseDto>> GetAll(
        EnrollmentQueryParameters parameters)
    {
        IQueryable<Enrollment> query = _context.Enrollments;

        // 1. Filter by StudentId.
        if (parameters.StudentId.HasValue)
        {
            query = query.Where(e =>
                e.StudentId == parameters.StudentId.Value);
        }

        // 2. Filter by CourseId.
        if (parameters.CourseId.HasValue)
        {
            query = query.Where(e =>
                e.CourseId == parameters.CourseId.Value);
        }

        // 3. Count filtered records.
        int totalCount = await query.CountAsync();

        bool descending = parameters.SortOrder == "desc";

        // 4. Sorting.
        IOrderedQueryable<Enrollment> sortedEnrollments =
            parameters.SortBy switch
            {
                "studentid" => descending
                    ? query.OrderByDescending(e => e.StudentId)
                        .ThenBy(e => e.Id)
                    : query.OrderBy(e => e.StudentId)
                        .ThenBy(e => e.Id),

                "courseid" => descending
                    ? query.OrderByDescending(e => e.CourseId)
                        .ThenBy(e => e.Id)
                    : query.OrderBy(e => e.CourseId)
                        .ThenBy(e => e.Id),

                "status" => descending
                    ? query.OrderByDescending(e => e.Status)
                        .ThenBy(e => e.Id)
                    : query.OrderBy(e => e.Status)
                        .ThenBy(e => e.Id),

                "enrolledat" => descending
                    ? query.OrderByDescending(e => e.EnrolledAt)
                        .ThenBy(e => e.Id)
                    : query.OrderBy(e => e.EnrolledAt)
                        .ThenBy(e => e.Id),

                _ => descending
                    ? query.OrderByDescending(e => e.Id)
                    : query.OrderBy(e => e.Id)
            };

        // 5. Pagination.
        int skip = (parameters.Page - 1) * parameters.PageSize;

        var items = await sortedEnrollments
            .Skip(skip)
            .Take(parameters.PageSize)
            .Select(e => new EnrollmentResponseDto
            {
                Id = e.Id,
                StudentId = e.StudentId,
                CourseId = e.CourseId,
                Status = e.Status,
                EnrolledAt = e.EnrolledAt
            })
            .ToListAsync();

        return new PagedResponseDto<EnrollmentResponseDto>
        {
            Items = items,
            Page = parameters.Page,
            PageSize = parameters.PageSize,
            TotalCount = totalCount
        };
    }

    public async Task<EnrollmentResponseDto?> GetById(int id)
    {
        var enrollment = await _context.Enrollments
            .FindAsync(id);

        if (enrollment is null)
            return null;

        return MapToResponse(enrollment);
    }

    public async Task<EnrollmentOperationResult> Register(
        CreateEnrollmentRequestDto request)
    {
        await using var transaction =
            await _context.Database.BeginTransactionAsync(
                IsolationLevel.Serializable);

        // 1. Check whether the student exists.
        var student = await _context.Students
            .FindAsync(request.StudentId);

        if (student is null)
        {
            return EnrollmentOperationResult.Failed(
                EnrollmentError.StudentNotFound);
        }

        // 2. Check whether the course exists.
        var course = await _context.Courses
            .FindAsync(request.CourseId);

        if (course is null)
        {
            return EnrollmentOperationResult.Failed(
                EnrollmentError.CourseNotFound);
        }

        // 3. Prevent duplicate active enrollment.
        bool alreadyEnrolled = await _context.Enrollments
            .AnyAsync(e =>
                e.StudentId == request.StudentId &&
                e.CourseId == request.CourseId &&
                e.Status != EnrollmentStatus.Cancelled);

        if (alreadyEnrolled)
        {
            return EnrollmentOperationResult.Failed(
                EnrollmentError.AlreadyEnrolled);
        }

        // 4. Count occupied seats.
        int occupiedSeats = await _context.Enrollments
            .CountAsync(e =>
                e.CourseId == course.Id &&
                (e.Status == EnrollmentStatus.Registered ||
                 e.Status == EnrollmentStatus.Paid));

        // 5. Determine enrollment status.
        var status = occupiedSeats < course.Capacity
            ? EnrollmentStatus.Registered
            : EnrollmentStatus.Waiting;

        // 6. Create enrollment.
        var enrollment = new Enrollment
        {
            StudentId = student.Id,
            CourseId = course.Id,
            Status = status,
            EnrolledAt = DateTime.UtcNow
        };

        _context.Enrollments.Add(enrollment);

        await _context.SaveChangesAsync();

        await transaction.CommitAsync();

        return EnrollmentOperationResult.Succeeded(
            MapToResponse(enrollment));
    }

    public async Task<EnrollmentOperationResult> Cancel(int id)
    {
        await using var transaction =
            await _context.Database.BeginTransactionAsync(
                IsolationLevel.Serializable);

        // 1. Find enrollment.
        var enrollment = await _context.Enrollments
            .FindAsync(id);

        if (enrollment is null)
        {
            return EnrollmentOperationResult.Failed(
                EnrollmentError.EnrollmentNotFound);
        }

        // 2. Finished enrollments cannot be cancelled.
        if (enrollment.Status == EnrollmentStatus.Finished)
        {
            return EnrollmentOperationResult.Failed(
                EnrollmentError.CannotCancelFinishedEnrollment);
        }

        // 3. Check whether the enrollment occupied a seat.
        bool wasOccupyingSeat =
            enrollment.Status == EnrollmentStatus.Registered ||
            enrollment.Status == EnrollmentStatus.Paid;

        // 4. Cancel enrollment.
        enrollment.Status = EnrollmentStatus.Cancelled;

        // 5. Promote the oldest waiting student if a seat was freed.
        if (wasOccupyingSeat)
        {
            var nextWaitingEnrollment = await _context.Enrollments
                .Where(e =>
                    e.CourseId == enrollment.CourseId &&
                    e.Status == EnrollmentStatus.Waiting)
                .OrderBy(e => e.EnrolledAt)
                .ThenBy(e => e.Id)
                .FirstOrDefaultAsync();

            if (nextWaitingEnrollment is not null)
            {
                nextWaitingEnrollment.Status =
                    EnrollmentStatus.Registered;
            }
        }

        // 6. Save both changes together.
        await _context.SaveChangesAsync();

        await transaction.CommitAsync();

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
