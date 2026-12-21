using Microsoft.EntityFrameworkCore;
using TrainingCenterManagement.API.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using TrainingCenterManagement.API.Models.Identity;

namespace TrainingCenterManagement.API.Data;

public class TrainingCenterDbContext : IdentityDbContext<ApplicationUser, IdentityRole, string>
{
    public TrainingCenterDbContext(
        Microsoft.EntityFrameworkCore.DbContextOptions<TrainingCenterDbContext> options)
        : base(options)
    {
    }

    public DbSet<Student> Students => Set<Student>();

    public DbSet<Course> Courses => Set<Course>();

    public DbSet<Enrollment> Enrollments => Set<Enrollment>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.ApplyConfigurationsFromAssembly(
            typeof(TrainingCenterDbContext).Assembly);
    }
}