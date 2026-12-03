using Microsoft.EntityFrameworkCore;
using TrainingCenterManagement.API.Models;

namespace TrainingCenterManagement.API.Data;

public class TrainingCenterDbContext : DbContext
{
    public TrainingCenterDbContext(
        Microsoft.EntityFrameworkCore.DbContextOptions<TrainingCenterDbContext> options)
        : base(options)
    {
    }

    public DbSet<Student> Students => Set<Student>();

    public DbSet<Course> Courses => Set<Course>();

    public DbSet<Enrollment> Enrollments => Set<Enrollment>();
}