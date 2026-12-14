using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using aspnetWebApp.Models;
using aspnetWebApp.Data;


namespace aspnetWebApp.Pages;

public class ResumeModel : PageModel
{
    private readonly ApplicationDbContext _context;
    public ResumeModel(ApplicationDbContext context)
    {
        _context = context;
    }
    public bool CanEdit => User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value == Resume.UserId;
    public Student Resume { get; set; } = new();
    public async Task<IActionResult> OnGetAsync(int id)
    {
        var student = await _context.Students
        .AsNoTracking()
        .FirstOrDefaultAsync(student => student.Id == id );
        if (student == null)
        {
            return NotFound();
        }
        Resume = student;
        return Page();
    }
}