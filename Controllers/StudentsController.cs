
using Microsoft.AspNetCore.Mvc;
using TrainingCenterManagement.API.DTOs.Common;
using TrainingCenterManagement.API.DTOs.Students;
using TrainingCenterManagement.API.Interfaces;
using Microsoft.AspNetCore.Authorization;

namespace TrainingCenterManagement.API.Controllers;

[Authorize]
[Tags("Students")]
[ApiController]
[Route("api/[controller]")]
public class StudentsController : ControllerBase
{
    private readonly IStudentService _studentService;

    public StudentsController(IStudentService studentService)
    {
        _studentService = studentService;
    }

    [Authorize(Policy = "TrainingStaff")]
    [HttpGet]
    [EndpointSummary("Get all students")]
    [EndpointDescription(
        "Returns all students registered in the training center.")]
    [ProducesResponseType(
        typeof(PagedResponseDto<StudentResponseDto>),
        StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<PagedResponseDto<StudentResponseDto>>> GetAll(
        [FromQuery] StudentQueryParameters parameters)
    {
        var students = await _studentService.GetAll(parameters);

        return Ok(students);
    }
    [Authorize(Roles = "Admin,Instructor")]
    [HttpGet("{id:int}")]
    [EndpointSummary("Get student by ID")]
    [EndpointDescription(
        "Returns a student using the specified student ID.")]
    [ProducesResponseType(
        typeof(StudentResponseDto),
        StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<StudentResponseDto>> GetById(int id)
    {
        var student = await _studentService.GetById(id);

        if (student is null)
        {
            return NotFound();
        }

        return Ok(student);
    }

    [Authorize(Roles = "Admin")]
    [HttpPost]
    [EndpointSummary("Create a student")]
    [EndpointDescription(
        "Creates a new student after validating the submitted data.")]
    [ProducesResponseType(
        typeof(StudentResponseDto),
        StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<ActionResult<StudentResponseDto>> Create(
        CreateStudentRequestDto request)
    {
        var student = await _studentService.Create(request);

        return CreatedAtAction(
            nameof(GetById),
            new { id = student.Id },
            student);
    }
    [Authorize(Roles = "Admin")]
    [HttpPut("{id:int}")]
    [EndpointSummary("Update a student")]
    [EndpointDescription(
        "Updates an existing student's information.")]
    [ProducesResponseType(
        typeof(StudentResponseDto),
        StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<ActionResult<StudentResponseDto>> Update(
        int id,
        UpdateStudentRequestDto request)
    {
        var student = await _studentService.Update(id, request);

        if (student is null)
        {
            return NotFound();
        }

        return Ok(student);
    }
    [Authorize(Roles = "Admin")]
    [HttpDelete("{id:int}")]
    [EndpointSummary("Delete a student")]
    [EndpointDescription(
        "Deletes a student using the specified student ID.")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> Delete(int id)
    {
        var deleted = await _studentService.Delete(id);

        if (!deleted)
        {
            return NotFound();
        }

        return NoContent();
    }

    [Authorize(Roles = "Admin,Instructor")]
    [HttpGet("{id:int}/details")]
    public async Task<ActionResult<StudentDetailsResponseDto>> GetDetails(int id)
    {
        var student = await _studentService.GetDetailsAsync(id);

        if (student is null)
        {
            return NotFound();
        }

        return Ok(student);
    }

}
