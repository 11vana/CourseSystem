using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using CourseSystem.Models;
using CourseSystem.DataAccess;

public class ListItemsController : Controller
{
    private readonly ApplicationDbContext _context;
    private readonly IWebHostEnvironment _environment;

    public ListItemsController(
        ApplicationDbContext context,
        IWebHostEnvironment environment)
    {
        _context = context;
        _environment = environment;
    }

    // GET: LISTITEMS
    public async Task<IActionResult> Index()
    {
        return View(await _context.ListItems.ToListAsync());
    }

    // GET: LISTITEMS/Details/5
    public async Task<IActionResult> Details(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var listitem = await _context.ListItems
            .FirstOrDefaultAsync(m => m.Id == id);

        if (listitem == null)
        {
            return NotFound();
        }

        return View(listitem);
    }

    // GET: LISTITEMS/Create
    public IActionResult Create()
    {
        return View();
    }

    // POST: LISTITEMS/Create
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(
        [Bind("Id,Name,Description,DeadLine")] ListItem listitem,
        IFormFile? file)
    {
        if (file != null && file.Length > 0)
        {
            string extension = Path.GetExtension(file.FileName).ToLowerInvariant();

            string[] allowedExtensions =
            {
                ".pdf", ".jpg", ".jpeg", ".png", ".docx", ".sql"
            };

            if (!allowedExtensions.Contains(extension))
            {
                ModelState.AddModelError("file", "File type is not allowed.");
            }

            if (file.Length > 10 * 1024 * 1024)
            {
                ModelState.AddModelError("file", "File size must not exceed 10 MB.");
            }
        }

        if (ModelState.IsValid)
        {
            if (file != null && file.Length > 0)
            {
                string uploadsFolder = Path.Combine(
                    _environment.WebRootPath, "uploads");

                Directory.CreateDirectory(uploadsFolder);

                string uniqueFileName =
                    Guid.NewGuid().ToString() +
                    Path.GetExtension(file.FileName).ToLowerInvariant();

                string filePath = Path.Combine(
                    uploadsFolder, uniqueFileName);

                using (var fileStream = new FileStream(filePath, FileMode.Create))
                {
                    await file.CopyToAsync(fileStream);
                }

                listitem.FileName = uniqueFileName;
            }

            _context.Add(listitem);
            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Index));
        }

        return View(listitem);
    }

    // GET: LISTITEMS/Edit/5
    public async Task<IActionResult> Edit(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var listitem = await _context.ListItems.FindAsync(id);

        if (listitem == null)
        {
            return NotFound();
        }

        return View(listitem);
    }

    // POST: LISTITEMS/Edit/5
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(
        int? id,
        [Bind("Id,Name,Description,DeadLine")] ListItem listitem)
    {
        if (id != listitem.Id)
        {
            return NotFound();
        }

        if (ModelState.IsValid)
        {
            var existingItem = await _context.ListItems.FindAsync(id);

            if (existingItem == null)
            {
                return NotFound();
            }

            existingItem.Name = listitem.Name;
            existingItem.Description = listitem.Description;
            existingItem.DeadLine = listitem.DeadLine;

            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Index));
        }

        return View(listitem);
    }

    // GET: LISTITEMS/Delete/5
    public async Task<IActionResult> Delete(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var listitem = await _context.ListItems
            .FirstOrDefaultAsync(m => m.Id == id);

        if (listitem == null)
        {
            return NotFound();
        }

        return View(listitem);
    }

    // POST: LISTITEMS/Delete/5
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int? id)
    {
        var listitem = await _context.ListItems.FindAsync(id);

        if (listitem != null)
        {
            _context.ListItems.Remove(listitem);
        }

        await _context.SaveChangesAsync();

        return RedirectToAction(nameof(Index));
    }

    private bool ListItemExists(int? id)
    {
        return _context.ListItems.Any(e => e.Id == id);
    }
}