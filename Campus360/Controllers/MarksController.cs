using Campus360.Models;
using Campus360.Services;
using Campus360.Exceptions;
using Microsoft.AspNetCore.Mvc;

namespace Campus360.Controllers;

[ApiController]
[Route("api/[controller]")]
public class MarksController : ControllerBase
{
    private readonly IMarksService _service;
    public MarksController(IMarksService service) { _service = service; }

    [HttpGet]
    public async Task<IActionResult> GetAll() => Ok(await _service.GetAllAsync());

    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetById(int id)
    {
        try { return Ok(await _service.GetByIdAsync(id)); }
        catch (MarksNotFoundException ex) { return NotFound(new { message = ex.Message }); }
    }

    [HttpGet("student/{studentId:int}")]
    public async Task<IActionResult> GetByStudent(int studentId) =>
        Ok(await _service.GetByStudentAsync(studentId));

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] MarkRequest request)
    {
        try
        {
            var mark = await _service.CreateAsync(request);
            return CreatedAtAction(nameof(GetById), new { id = mark.Id }, mark);
        }
        catch (DuplicateMarksException ex) { return Conflict(new { message = ex.Message }); }
        catch (InvalidMarksException ex) { return BadRequest(new { message = ex.Message }); }
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, [FromBody] MarkRequest request)
    {
        try { return Ok(await _service.UpdateAsync(id, request)); }
        catch (MarksNotFoundException ex) { return NotFound(new { message = ex.Message }); }
        catch (DuplicateMarksException ex) { return Conflict(new { message = ex.Message }); }
        catch (InvalidMarksException ex) { return BadRequest(new { message = ex.Message }); }
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        try { await _service.DeleteAsync(id); return NoContent(); }
        catch (MarksNotFoundException ex) { return NotFound(new { message = ex.Message }); }
    }
}
