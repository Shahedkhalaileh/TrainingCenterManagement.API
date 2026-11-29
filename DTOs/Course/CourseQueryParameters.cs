
using System.ComponentModel.DataAnnotations;

namespace TrainingCenterManagement.API.DTOs.Courses;

public class CourseQueryParameters
{
    [Range(1, 1_000_000)]
    public int Page { get; set; } = 1;

    [Range(1, 100)]
    public int PageSize { get; set; } = 10;

    [StringLength(100)]
    public string? SearchTerm { get; set; }

    [Range(1, int.MaxValue)]
    public int? Capacity { get; set; }

    [RegularExpression(
        "^(id|name|capacity)$")]
    public string SortBy { get; set; } = "id";

    [RegularExpression(
        "^(asc|desc)$")]
    public string SortOrder { get; set; } = "asc";
}
