using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using StudentMvcLab.Data;
using StudentMvcLab.Models;

namespace StudentMvcLab.Controllers;

public class CoursesController(SchoolContext context) : Controller
{
    public async Task<IActionResult> Index(string? searchString, int? departmentId)
    {
        var query = context.Courses
            .Include(c => c.Department)
            .Include(c => c.Enrollments)
            .AsQueryable();

        if (!string.IsNullOrWhiteSpace(searchString))
            query = query.Where(c => c.Title.Contains(searchString));
        if (departmentId.HasValue)
            query = query.Where(c => c.DepartmentId == departmentId.Value);

        ViewBag.Departments = new SelectList(await context.Departments.OrderBy(d => d.Name).ToListAsync(), "Id", "Name", departmentId);
        ViewBag.CurrentSearch = searchString;
        return View(await query.OrderBy(c => c.Title).ToListAsync());
    }

    public async Task<IActionResult> Create()
    {
        await PopulateDepartments();
        return View();
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(Course course)
    {
        if (ModelState.IsValid)
        {
            context.Add(course);
            await context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
        await PopulateDepartments(course.DepartmentId);
        return View(course);
    }

    public async Task<IActionResult> Edit(int? id)
    {
        if (id == null) return NotFound();
        var course = await context.Courses.FindAsync(id);
        if (course == null) return NotFound();
        await PopulateDepartments(course.DepartmentId);
        return View(course);
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, Course course)
    {
        if (id != course.Id) return NotFound();
        if (ModelState.IsValid)
        {
            context.Update(course);
            await context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
        await PopulateDepartments(course.DepartmentId);
        return View(course);
    }

    public async Task<IActionResult> Delete(int? id)
    {
        if (id == null) return NotFound();
        var course = await context.Courses.Include(c => c.Department).FirstOrDefaultAsync(c => c.Id == id);
        return course == null ? NotFound() : View(course);
    }

    [HttpPost, ActionName("Delete"), ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var course = await context.Courses.FindAsync(id);
        if (course == null) return NotFound();
        if (await context.Enrollments.AnyAsync(e => e.CourseId == id))
        {
            ModelState.AddModelError(string.Empty, "Cannot delete a course that has enrollments.");
            await context.Entry(course).Reference(c => c.Department).LoadAsync();
            return View("Delete", course);
        }
        context.Courses.Remove(course);
        await context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    private async Task PopulateDepartments(int? selectedId = null) =>
        ViewBag.Departments = new SelectList(await context.Departments.OrderBy(d => d.Name).ToListAsync(), "Id", "Name", selectedId);
}
