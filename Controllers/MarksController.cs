using Campus360.Models;
using Campus360.Services;
using Microsoft.AspNetCore.Mvc;

namespace Campus360.Controllers;

public class MarksController : Controller
{
    private readonly IMarksService _marksService;

    public MarksController(IMarksService marksService)
    {
        _marksService = marksService;
    }

    public async Task<IActionResult> Index(string? search, string? examType)
    {
        ViewBag.Search = search;
        ViewBag.ExamType = examType;
        return View(await _marksService.GetAllAsync(search, examType));
    }

    public async Task<IActionResult> Details(int id)
    {
        var marks = await _marksService.GetByIdAsync(id);
        return marks == null ? NotFound() : View(marks);
    }

    public IActionResult Create() => View(new Marks());

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(Marks marks)
    {
        if (!ModelState.IsValid)
            return View(marks);

        var error = await _marksService.CreateAsync(marks);
        if (error != null)
        {
            ModelState.AddModelError(string.Empty, error);
            return View(marks);
        }

        TempData["Success"] = "Marks added successfully.";
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Edit(int id)
    {
        var marks = await _marksService.GetByIdAsync(id);
        return marks == null ? NotFound() : View(marks);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, Marks marks)
    {
        if (id != marks.MarksId)
            return BadRequest();

        if (!ModelState.IsValid)
            return View(marks);

        var error = await _marksService.UpdateAsync(marks);
        if (error != null)
        {
            ModelState.AddModelError(string.Empty, error);
            return View(marks);
        }

        TempData["Success"] = "Marks updated successfully.";
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Delete(int id)
    {
        var marks = await _marksService.GetByIdAsync(id);
        return marks == null ? NotFound() : View(marks);
    }

    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var deleted = await _marksService.DeleteAsync(id);
        if (!deleted)
            return NotFound();

        TempData["Success"] = "Marks deleted successfully.";
        return RedirectToAction(nameof(Index));
    }
}
