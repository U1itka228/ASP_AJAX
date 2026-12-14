using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Authorization;
using Microsoft.EntityFrameworkCore;
using aspnetWebApp.Models;
using aspnetWebApp.Data;
using System.Security.Claims;

namespace aspnetWebApp.Pages;

[Authorize]
public class CreateResumeModel(ApplicationDbContext context) : PageModel
{
    [BindProperty]
    public ResumeInput Input { get; set; } = new();

    public void OnGet() { }

    public async Task<IActionResult> OnPostAsync()
    {
        if (!string.IsNullOrEmpty(Input.EmploymentType) && !ResumeInput.EmploymentTypes.Contains(Input.EmploymentType))
            ModelState.AddModelError("Input.EmploymentType", "Выберите формат работы из списка");
        if (!ModelState.IsValid)
            return new JsonResult(new { errors = ModelState.Values.SelectMany(v => v.Errors).Select(e => string.IsNullOrEmpty(e.ErrorMessage) ? "Некорректное значение" : e.ErrorMessage).ToArray() }) { StatusCode = 400 };

        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (userId == null) return Challenge();
        var student = new Student { UserId = userId };
        Input.ApplyTo(student);
        context.Students.Add(student);
        await context.SaveChangesAsync();
        return new JsonResult(new { student.Id, student.Name, student.DesiredPosition, student.City, student.EmploymentType, student.Experience, url = Url.Page("/Resume", new { id = student.Id }) });
    }

    public async Task<IActionResult> OnGetStudentsAsync()
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        var students = await context.Students.AsNoTracking().OrderByDescending(s => s.Id)
            .Select(s => new { s.Id, s.Name, s.Speciality, s.Course, s.DesiredPosition, s.City, s.EmploymentType, canDelete = s.UserId == userId })
            .ToListAsync();
        return new JsonResult(students);
    }

    public async Task<IActionResult> OnPostDeleteAsync(int id)
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        var student = await context.Students.FirstOrDefaultAsync(x => x.Id == id && x.UserId == userId);
        if (student == null)
            return new JsonResult(new { success = false, message = "Резюме не найдено или нет прав на удаление" });
        context.Students.Remove(student);
        await context.SaveChangesAsync();
        return new JsonResult(new { success = true });
    }
}
