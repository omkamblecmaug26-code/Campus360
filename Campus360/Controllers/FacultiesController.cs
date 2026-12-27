
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Campus360.Models;
using Campus360.Data;

public class FacultiesController : Controller
{
    private readonly ApplicationDbContext _context;

    public FacultiesController(ApplicationDbContext context)
    {
        _context = context;
    }

    // GET: FACULTYS
    public async Task<IActionResult> Index()    
    {
        return View(await _context.Faculties.ToListAsync());
    }

    // GET: FACULTYS/Details/5
    public async Task<IActionResult> Details(int? userid)
    {
        if (userid == null)
        {
            return NotFound();
        }

        var faculty = await _context.Faculties
            .FirstOrDefaultAsync(m => m.UserId == userid);
        if (faculty == null)
        {
            return NotFound();
        }

        return View(faculty);
    }

    // GET: FACULTYS/Create
    public IActionResult Create()
    {
        return View();
    }

    // POST: FACULTYS/Create
    // To protect from overposting attacks, enable the specific properties you want to bind to.
    // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([Bind("UserId,DepartmentId,Specialization,Designation,User,Department")] Faculty faculty)
    {
        if (ModelState.IsValid)
        {
            _context.Add(faculty);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
        return View(faculty);
    }

    // GET: FACULTYS/Edit/5
    public async Task<IActionResult> Edit(int? userid)
    {
        if (userid == null)
        {
            return NotFound();
        }

        var faculty = await _context.Faculties.FindAsync(userid);
        if (faculty == null)
        {
            return NotFound();
        }
        return View(faculty);
    }

    // POST: FACULTYS/Edit/5
    // To protect from overposting attacks, enable the specific properties you want to bind to.
    // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int? userid, [Bind("UserId,DepartmentId,Specialization,Designation,User,Department")] Faculty faculty)
    {
        if (userid != faculty.UserId)
        {
            return NotFound();
        }

        if (ModelState.IsValid)
        {
            try
            {
                _context.Update(faculty);
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!FacultyExists(faculty.UserId))
                {
                    return NotFound();
                }
                else
                {
                    throw;
                }
            }
            return RedirectToAction(nameof(Index));
        }
        return View(faculty);
    }

    // GET: FACULTYS/Delete/5
    public async Task<IActionResult> Delete(int? userid)
    {
        if (userid == null)
        {
            return NotFound();
        }

        var faculty = await _context.Faculties
            .FirstOrDefaultAsync(m => m.UserId == userid);
        if (faculty == null)
        {
            return NotFound();
        }

        return View(faculty);
    }

    // POST: FACULTYS/Delete/5
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int? userid)
    {
        var faculty = await _context.Faculties.FindAsync(userid);
        if (faculty != null)
        {
            _context.Faculties.Remove(faculty);
        }

        await _context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    private bool FacultyExists(int? userid)
    {
        return _context.Faculties.Any(e => e.UserId == userid);
    }
}
