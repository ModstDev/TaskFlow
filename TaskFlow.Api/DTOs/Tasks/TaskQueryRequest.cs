using System.ComponentModel.DataAnnotations;
using TaskFlow.Api.Entities;

namespace TaskFlow.Api.DTOs.Tasks;

public class TaskQueryRequest
{
    [Range(1, int.MaxValue)]
    public int Page { get; set; } = 1;

    [Range(1, 100)]
    public int PageSize { get; set; } = 10;

    public TaskItemStatus? Status { get; set; }

    public TaskPriority? Priority { get; set; }

    public string? Search { get; set; }

    [RegularExpression(
    "^(createdAt|dueDate|priority|title)$",
    ErrorMessage = "SortBy must be createdAt, dueDate, priority or title.")]
    public string SortBy { get; set; } = "createdAt";
    public bool SortDescending { get; set; } = true;
}