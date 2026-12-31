using Campus360.Models;
using Campus360.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;
using Campus360.Services;
using Campus360.Exceptions;
using Microsoft.AspNetCore.Mvc;

namespace Campus360.Controllers;

[ApiController]
[Route("api/[controller]")]
public class MarksController : Controller
{
    private readonly IMarksService _service;
    private readonly ApplicationDbContext _db;

    public MarksController(IMarksService service, ApplicationDbContext db)
    {
        _service = service;
        _db = db;
    }

    // Student-facing MVC page. The absolute route keeps the existing API routes unchanged.
    [Authorize(Roles = "Student")]
    [HttpGet("~/Marks")]
    public async Task<IActionResult> Index()
    {
        var userIdValue = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (!int.TryParse(userIdValue, out var studentId))
            return Forbid();

        var marks = await (
            from mark in _db.Marks.AsNoTracking()
            join subject in _db.Subjects.AsNoTracking()
                on mark.SubjectId equals subject.SubjectId
            where mark.StudentId == studentId
            orderby subject.SubjectName, mark.ExamType
            select new Campus360.ViewModels.StudentMarkItemViewModel
            {
                SubjectName = subject.SubjectName,
                SubjectCode = subject.SubjectCode,
                ExamType = mark.ExamType,
                MarksGot = mark.MarksGot,
                TotalMarks = mark.TotalMarks,
                Grade = mark.Grade,
                Remark = mark.Remark
            }).ToListAsync();

        var model = new Campus360.ViewModels.StudentMarksViewModel
        {
            Marks = marks
        };

        return View("~/Views/Marks/Index.cshtml", model);
    }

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
