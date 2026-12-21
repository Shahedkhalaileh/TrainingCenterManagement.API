using Microsoft.AspNetCore.Identity;

namespace TrainingCenterManagement.API.Models.Identity;

public class ApplicationUser : IdentityUser
{
    public string FullName { get; set; } = string.Empty;
}