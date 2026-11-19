using Microsoft.AspNetCore.Mvc;
using TrainingCenterManagement.API.DTOs.Students;
using TrainingCenterManagement.API.Interfaces;

namespace TrainingCenterManagement.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class StudentsController : ControllerBase
{
    private readonly IStudentService _studentService;

    public StudentsController(IStudentService studentService)
    {
        _studentService = studentService;
    }

    [HttpGet]
    public ActionResult<List<StudentResponseDto>> GetAll()
    {
        var students = _studentService.GetAll();

        return Ok(students);
    }

    [HttpGet("{id:int}")]
    public ActionResult<StudentResponseDto> GetById(int id)
    {
        var student = _studentService.GetById(id);

        if (student is null)
            return NotFound();

        return Ok(student);
    }

    [HttpPost]
    public ActionResult<StudentResponseDto> Create(
        CreateStudentRequestDto request)
    {
        var student = _studentService.Create(request);

        return CreatedAtAction(
            nameof(GetById),
            new { id = student.Id },
            student
        );
    }

    [HttpPut("{id:int}")]
    public ActionResult<StudentResponseDto> Update(
        int id,
        UpdateStudentRequestDto request)
    {
        var student = _studentService.Update(id, request);

        if (student is null)
            return NotFound();

        return Ok(student);
    }

    [HttpDelete("{id:int}")]
    public IActionResult Delete(int id)
    {
        var deleted = _studentService.Delete(id);

        if (!deleted)
            return NotFound();

        return NoContent();
    }
}