using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Authorization;
using Microsoft.EntityFrameworkCore;
using aspnetWebApp.Models;
using aspnetWebApp.Data;
using System.Security.Claims;

namespace aspnetWebApp.Pages;

[Authorize]
public class EditResumeModel(ApplicationDbContext context) : PageModel
{
    public int ResumeId { get; private set; }
    [BindProperty]
    public ResumeInput Input { get; set; } = new();
    [BindProperty]
    public string? TechnologiesText { get; set; }

    public async Task<IActionResult> OnGetAsync(int id)
    {
        var student = await FindOwnedAsync(id);
        if (student == null) return NotFound();
        ResumeId = id;
        Input = ResumeInput.FromStudent(student);
        TechnologiesText = string.Join(", ", student.Technologies);
        return Page();
    }

    public async Task<IActionResult> OnPostAsync(int id)
    {
        var student = await FindOwnedAsync(id);
        if (student == null) return NotFound();
        ResumeId = id;
        if (!string.IsNullOrEmpty(Input.EmploymentType) && !ResumeInput.EmploymentTypes.Contains(Input.EmploymentType))
            ModelState.AddModelError("Input.EmploymentType", "Выберите формат работы из списка");
        if (!ModelState.IsValid) return Page();
        Input.Technologies = (TechnologiesText ?? "").Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
        Input.ApplyTo(student);
        await context.SaveChangesAsync();
        return RedirectToPage("/Resume", new { id = student.Id });
    }

    private Task<Student?> FindOwnedAsync(int id)
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        return context.Students.FirstOrDefaultAsync(s => s.Id == id && s.UserId == userId);
    }
}
