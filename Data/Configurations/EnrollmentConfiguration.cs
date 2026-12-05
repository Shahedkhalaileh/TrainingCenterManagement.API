using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TrainingCenterManagement.API.Models;

namespace TrainingCenterManagement.API.Data.Configurations;

public class EnrollmentConfiguration
    : IEntityTypeConfiguration<Enrollment>
{
    public void Configure(EntityTypeBuilder<Enrollment> builder)
    {
        // Table name and Status constraint
        builder.ToTable("Enrollments", "dbo", table =>
        {
            table.HasCheckConstraint(
                "CK_Enrollments_Status",
                "[Status] IN " +
                "(N'Registered', N'Paid', N'Cancelled', " +
                "N'Finished', N'Waiting')"
            );
        });

        // Primary Key
        builder.HasKey(e => e.Id)
            .HasName("PK_Enrollments");

        // Id mapping
        builder.Property(e => e.Id)
            .HasColumnName("EnrollmentId")
            .ValueGeneratedOnAdd();

        // Foreign Key properties
        builder.Property(e => e.StudentId)
            .IsRequired();

        builder.Property(e => e.CourseId)
            .IsRequired();

        // Enum conversion
        builder.Property(e => e.Status)
            .HasConversion<string>()
            .HasMaxLength(20)
            .IsRequired();

        // Enrollment date
        builder.Property(e => e.EnrolledAt)
            .HasColumnType("datetime2(7)")
            .IsRequired();

        // Student relationship
        builder.HasOne(e => e.Student)
            .WithMany(s => s.Enrollments)
            .HasForeignKey(e => e.StudentId)
            .OnDelete(DeleteBehavior.NoAction)
            .HasConstraintName("FK_Enrollments_Students");

        // Course relationship
        builder.HasOne(e => e.Course)
            .WithMany(c => c.Enrollments)
            .HasForeignKey(e => e.CourseId)
            .OnDelete(DeleteBehavior.NoAction)
            .HasConstraintName("FK_Enrollments_Courses");

        // Prevent duplicate non-cancelled enrollments
        builder.HasIndex(e => new
        {
            e.StudentId,
            e.CourseId
        })
            .IsUnique()
            .HasDatabaseName(
                "UX_Enrollments_Student_Course_Active"
            )
            .HasFilter("[Status] <> N'Cancelled'");

        // Indexes supporting relationship/history queries
        builder.HasIndex(e => e.StudentId)
            .HasDatabaseName("IX_Enrollments_StudentId");

        builder.HasIndex(e => e.CourseId)
            .HasDatabaseName("IX_Enrollments_CourseId");
    }
}