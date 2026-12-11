using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using StudentMvcLab.Data;
using StudentMvcLab.Models;

namespace StudentMvcLab.Controllers;

public class DepartmentsController(SchoolContext context) : Controller
{
    public async Task<IActionResult> Index() => View(await context.Departments.Include(d => d.Courses).OrderBy(d => d.Name).ToListAsync());

    public IActionResult Create() => View();

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(Department department)
    {
        if (!ModelState.IsValid) return View(department);
        context.Add(department);
        await context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Edit(int? id)
    {
        if (id == null) return NotFound();
        var department = await context.Departments.FindAsync(id);
        return department == null ? NotFound() : View(department);
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, Department department)
    {
        if (id != department.Id) return NotFound();
        if (!ModelState.IsValid) return View(department);
        context.Update(department);
        await context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Delete(int? id)
    {
        if (id == null) return NotFound();
        var department = await context.Departments.FirstOrDefaultAsync(d => d.Id == id);
        return department == null ? NotFound() : View(department);
    }

    [HttpPost, ActionName("Delete"), ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var department = await context.Departments.Include(d => d.Courses).FirstOrDefaultAsync(d => d.Id == id);
        if (department == null) return NotFound();
        if (department.Courses.Any())
        {
            ModelState.AddModelError(string.Empty, "Cannot delete this department because it still has assigned courses.");
            return View("Delete", department);
        }
        context.Departments.Remove(department);
        await context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }
}
