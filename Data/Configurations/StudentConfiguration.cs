using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TrainingCenterManagement.API.Models;

namespace TrainingCenterManagement.API.Data.Configurations;

public class StudentConfiguration : IEntityTypeConfiguration<Student>
{
    public void Configure(EntityTypeBuilder<Student> builder)
    {
        // Table name and database constraint
        builder.ToTable("Students", "dbo", table =>
        {
            table.HasCheckConstraint(
                "CK_Students_Age",
                "[Age] >= 16 AND [Age] <= 100"
            );
        });

        // Primary Key
        builder.HasKey(s => s.Id)
            .HasName("PK_Students");

        // Id mapping
        builder.Property(s => s.Id)
            .HasColumnName("StudentId")
            .ValueGeneratedOnAdd();

        // FullName configuration
        builder.Property(s => s.FullName)
            .HasMaxLength(100)
            .IsRequired();

        // Email configuration
        builder.Property(s => s.Email)
            .HasMaxLength(254)
            .IsRequired();

        // Age configuration
        builder.Property(s => s.Age)
            .IsRequired();

        // Unique Email
        builder.HasIndex(s => s.Email)
            .IsUnique()
            .HasDatabaseName("UX_Students_Email");
    }
}