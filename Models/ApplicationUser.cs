using Microsoft.AspNetCore.Identity;

namespace aspnetWebApp.Models;

public class ApplicationUser : IdentityUser
{
    public string? City { get; set; }
    public string? Education { get; set; }
    public string? AboutMe { get; set; }
    public string DisplayName { get; set; } = "";
}
