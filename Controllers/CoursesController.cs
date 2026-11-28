
using Microsoft.AspNetCore.Mvc;
using TrainingCenterManagement.API.DTOs.Courses;
using TrainingCenterManagement.API.Interfaces;

namespace TrainingCenterManagement.API.Controllers;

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
    public ActionResult<List<CourseResponseDto>> GetAll()
    {
        var courses = _courseService.GetAll();

        return Ok(courses);
    }

    [HttpGet("{id:int}")]
    public ActionResult<CourseResponseDto> GetById(int id)
    {
        var course = _courseService.GetById(id);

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
    public ActionResult<CourseResponseDto> Create(
        CreateCourseRequestDto request)
    {
        var course = _courseService.Create(request);

        return CreatedAtAction(
            nameof(GetById),
            new { id = course.Id },
            course
        );
    }

    [HttpPut("{id:int}")]
    public ActionResult<CourseResponseDto> Update(
        int id,
        UpdateCourseRequestDto request)
    {
        var course = _courseService.Update(id, request);

        if (course is null)
            return NotFound();

        return Ok(course);
    }

    [HttpDelete("{id:int}")]
    public IActionResult Delete(int id)
    {
        var deleted = _courseService.Delete(id);

        if (!deleted)
            return NotFound();

        return NoContent();
    }
}
