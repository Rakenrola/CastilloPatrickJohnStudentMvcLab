using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using StudentMvcLab.Data;
using StudentMvcLab.Models;

namespace StudentMvcLab.Controllers;

public class EnrollmentsController(SchoolContext context) : Controller
{
    public async Task<IActionResult> Index() => View(await context.Enrollments
        .Include(e => e.Student).Include(e => e.Course).ThenInclude(c => c!.Department)
        .OrderBy(e => e.Id).ToListAsync());

    public async Task<IActionResult> Create()
    {
        await PopulateLists();
        return View();
    }

    public async Task<IActionResult> Edit(int? id)
    {
        if (id == null) return NotFound();
        var enrollment = await context.Enrollments.FindAsync(id);
        if (enrollment == null) return NotFound();
        await PopulateLists(enrollment.StudentId, enrollment.CourseId);
        return View(enrollment);
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, Enrollment enrollment)
    {
        if (id != enrollment.Id) return NotFound();
        if (!ModelState.IsValid)
        {
            await PopulateLists(enrollment.StudentId, enrollment.CourseId);
            return View(enrollment);
        }
        context.Update(enrollment);
        await context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(Enrollment enrollment)
    {
        if (ModelState.IsValid)
        {
            context.Add(enrollment);
            await context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
        await PopulateLists(enrollment.StudentId, enrollment.CourseId);
        return View(enrollment);
    }

    public async Task<IActionResult> Delete(int? id)
    {
        if (id == null) return NotFound();
        var enrollment = await context.Enrollments.Include(e => e.Student).Include(e => e.Course).FirstOrDefaultAsync(e => e.Id == id);
        return enrollment == null ? NotFound() : View(enrollment);
    }

    [HttpPost, ActionName("Delete"), ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var enrollment = await context.Enrollments.FindAsync(id);
        if (enrollment == null) return NotFound();
        context.Remove(enrollment);
        await context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    private async Task PopulateLists(int? studentId = null, int? courseId = null)
    {
        ViewBag.StudentId = new SelectList(await context.Students.OrderBy(s => s.Name).ToListAsync(), "Id", "Name", studentId);
        ViewBag.CourseId = new SelectList(await context.Courses.OrderBy(c => c.Title).ToListAsync(), "Id", "Title", courseId);
    }
}
