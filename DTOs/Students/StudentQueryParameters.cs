
using System.ComponentModel.DataAnnotations;

namespace TrainingCenterManagement.API.DTOs.Students;

public class StudentQueryParameters
{
    [Range(1, 1_000_000)]
    public int Page { get; set; } = 1;

    [Range(1, 100)]
    public int PageSize { get; set; } = 10;

    [StringLength(100)]
    public string? SearchTerm { get; set; }

    [Range(16, 100)]
    public int? Age { get; set; }

    [RegularExpression(
        "^(id|fullname|email|age)$")]
    public string SortBy { get; set; } = "id";

    [RegularExpression(
        "^(asc|desc)$")]
    public string SortOrder { get; set; } = "asc";
}
 