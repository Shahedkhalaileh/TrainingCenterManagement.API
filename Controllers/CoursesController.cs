
using Microsoft.AspNetCore.Mvc;
using TrainingCenterManagement.API.DTOs.Common;
using TrainingCenterManagement.API.DTOs.Courses;
using TrainingCenterManagement.API.Interfaces;

namespace TrainingCenterManagement.API.Controllers;

[Tags("Courses")]
[ApiController]
[Route("api/[controller]")]
public class CoursesController : ControllerBase
{
    private readonly ICourseService _courseService;

    public CoursesController(ICourseService courseService)
    {
        _courseService = courseService;
    }

    [HttpGet]
    [EndpointSummary("Get courses with pagination and filters")]
    [EndpointDescription(
        "Returns courses with optional filtering by name or capacity, with sorting and pagination.")]
    [ProducesResponseType(
        typeof(PagedResponseDto<CourseResponseDto>),
        StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<PagedResponseDto<CourseResponseDto>>> GetAll(
        [FromQuery] CourseQueryParameters parameters)
    {
        var courses = await _courseService.GetAll(parameters);

        return Ok(courses);
    }

    [HttpGet("{id:int}")]
    [EndpointSummary("Get course by ID")]
    [EndpointDescription(
        "Returns a specific course using the specified course ID.")]
    [ProducesResponseType(
        typeof(CourseResponseDto),
        StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<CourseResponseDto>> GetById(int id)
    {
        var course = await _courseService.GetById(id);

        if (course is null)
            return NotFound();

        return Ok(course);
    }

    [HttpPost]
    [EndpointSummary("Create a course")]
    [EndpointDescription(
        "Creates a new training course with the specified capacity.")]
    [ProducesResponseType(
        typeof(CourseResponseDto),
        StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<CourseResponseDto>> Create(
        CreateCourseRequestDto request)
    {
        var course = await _courseService.Create(request);

        return CreatedAtAction(
            nameof(GetById),
            new { id = course.Id },
            course);
    }

    [HttpPut("{id:int}")]
    [EndpointSummary("Update a course")]
    [EndpointDescription(
        "Updates an existing course's name and capacity.")]
    [ProducesResponseType(
        typeof(CourseResponseDto),
        StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<CourseResponseDto>> Update(
        int id,
        UpdateCourseRequestDto request)
    {
        var course = await _courseService.Update(id, request);

        if (course is null)
            return NotFound();

        return Ok(course);
    }

    [HttpDelete("{id:int}")]
    [EndpointSummary("Delete a course")]
    [EndpointDescription(
        "Deletes a course that has no enrollment records.")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> Delete(int id)
    {
        var deleted = await _courseService.Delete(id);

        if (!deleted)
            return NotFound();

        return NoContent();
    }
}
