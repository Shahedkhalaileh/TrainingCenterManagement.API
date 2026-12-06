
using Microsoft.AspNetCore.Mvc;
using TrainingCenterManagement.API.DTOs.Common;
using TrainingCenterManagement.API.DTOs.Enrollments;
using TrainingCenterManagement.API.Interfaces;

namespace TrainingCenterManagement.API.Controllers;

[Tags("Enrollments")]
[ApiController]
[Route("api/[controller]")]
public class EnrollmentsController : ControllerBase
{
    private readonly IEnrollmentService _enrollmentService;

    public EnrollmentsController(
        IEnrollmentService enrollmentService)
    {
        _enrollmentService = enrollmentService;
    }

    [HttpGet]
    [EndpointSummary("Get enrollments with pagination and filters")]
    [EndpointDescription(
        "Returns enrollments with optional filtering by StudentId or CourseId.")]
    [ProducesResponseType(
        typeof(PagedResponseDto<EnrollmentResponseDto>),
        StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<PagedResponseDto<EnrollmentResponseDto>>> GetAll(
        [FromQuery] EnrollmentQueryParameters parameters)
    {
        var enrollments = await _enrollmentService.GetAll(parameters);

        return Ok(enrollments);
    }

    [HttpGet("{id:int}")]
    [EndpointSummary("Get enrollment by ID")]
    [ProducesResponseType(
        typeof(EnrollmentResponseDto),
        StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<EnrollmentResponseDto>> GetById(int id)
    {
        var enrollment = await _enrollmentService.GetById(id);

        if (enrollment is null)
            return NotFound();

        return Ok(enrollment);
    }

    [HttpPost]
    [EndpointSummary("Register a student in a course")]
    [EndpointDescription(
        "Registers a student in a course or adds them to the waiting queue if the course is full.")]
    [ProducesResponseType(
        typeof(EnrollmentResponseDto),
        StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<ActionResult<EnrollmentResponseDto>> Register(
        CreateEnrollmentRequestDto request)
    {
        var result = await _enrollmentService.Register(request);

        if (!result.Success)
        {
            return result.Error switch
            {
                EnrollmentError.StudentNotFound =>
                    NotFound("Student not found."),

                EnrollmentError.CourseNotFound =>
                    NotFound("Course not found."),

                EnrollmentError.AlreadyEnrolled =>
                    Conflict("Student is already enrolled in this course."),

                _ => BadRequest()
            };
        }

        return CreatedAtAction(
            nameof(GetById),
            new { id = result.Enrollment!.Id },
            result.Enrollment);
    }

    [HttpDelete("{id:int}")]
    [EndpointSummary("Cancel an enrollment")]
    [EndpointDescription(
        "Cancels an active enrollment. Finished enrollments cannot be cancelled.")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> Cancel(int id)
    {
        var result = await _enrollmentService.Cancel(id);

        if (!result.Success)
        {
            return result.Error switch
            {
                EnrollmentError.EnrollmentNotFound =>
                    NotFound("Enrollment not found."),

                EnrollmentError.CannotCancelFinishedEnrollment =>
                    Conflict("A finished enrollment cannot be cancelled."),

                _ => BadRequest()
            };
        }

        return NoContent();
    }
}
