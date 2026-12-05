using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TrainingCenterManagement.API.Models;

namespace TrainingCenterManagement.API.Data.Configurations;

public class CourseConfiguration : IEntityTypeConfiguration<Course>
{
    public void Configure(EntityTypeBuilder<Course> builder)
    {
        // Table name and capacity constraint
        builder.ToTable("Courses", "dbo", table =>
        {
            table.HasCheckConstraint(
                "CK_Courses_Capacity",
                "[Capacity] > 0"
            );
        });

        // Primary Key
        builder.HasKey(c => c.Id)
            .HasName("PK_Courses");

        // Id mapping
        builder.Property(c => c.Id)
            .HasColumnName("CourseId")
            .ValueGeneratedOnAdd();

        // Course name
        builder.Property(c => c.Name)
            .HasMaxLength(100)
            .IsRequired();

        // Capacity
        builder.Property(c => c.Capacity)
            .IsRequired();
    }
}