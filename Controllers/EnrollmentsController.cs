
using Microsoft.AspNetCore.Mvc;
using TrainingCenterManagement.API.DTOs.Enrollments;
using TrainingCenterManagement.API.Interfaces;

namespace TrainingCenterManagement.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class EnrollmentsController : ControllerBase
{
    private readonly IEnrollmentService _enrollmentService;

    public EnrollmentsController(IEnrollmentService enrollmentService)
    {
        _enrollmentService = enrollmentService;
    }

    [HttpGet]
    public ActionResult<List<EnrollmentResponseDto>> GetAll()
    {
        var enrollments = _enrollmentService.GetAll();

        return Ok(enrollments);
    }

    [HttpGet("{id:int}")]
    public ActionResult<EnrollmentResponseDto> GetById(int id)
    {
        var enrollment = _enrollmentService.GetById(id);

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
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public ActionResult<EnrollmentResponseDto> Register(
        CreateEnrollmentRequestDto request)
    {
        var result = _enrollmentService.Register(request);

        if (!result.Success)
        {
            return result.Error switch
            {
                EnrollmentError.StudentNotFound => NotFound("Student not found."),
                EnrollmentError.CourseNotFound => NotFound("Course not found."),
                EnrollmentError.AlreadyEnrolled => Conflict("Student is already enrolled in this course."),
                _ => BadRequest()
            };
        }

        return CreatedAtAction(
            nameof(GetById),
            new { id = result.Enrollment!.Id },
            result.Enrollment
        );
    }

    [HttpDelete("{id:int}")]
    public IActionResult Cancel(int id)
    {
        var result = _enrollmentService.Cancel(id);

        if (!result.Success)
        {
            return result.Error switch
            {
                EnrollmentError.EnrollmentNotFound => NotFound("Enrollment not found."),
                EnrollmentError.CannotCancelFinishedEnrollment => Conflict("A finished enrollment cannot be cancelled."),
                _ => BadRequest()
            };
        }

        return Ok(result.Enrollment);
    }
}
