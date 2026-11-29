using System.ComponentModel.DataAnnotations;

namespace TrainingCenterManagement.API.DTOs.Enrollments;

public class EnrollmentQueryParameters
{
    [Range(1, 1_000_000)]
    public int Page { get; set; } = 1;

    [Range(1, 100)]
    public int PageSize { get; set; } = 10;

    [Range(1, int.MaxValue)]
    public int? StudentId { get; set; }

    [Range(1, int.MaxValue)]
    public int? CourseId { get; set; }

    [RegularExpression(
        "^(id|studentid|courseid|status|enrolledat)$")]
    public string SortBy { get; set; } = "id";

    [RegularExpression(
        "^(asc|desc)$")]
    public string SortOrder { get; set; } = "asc";
}
