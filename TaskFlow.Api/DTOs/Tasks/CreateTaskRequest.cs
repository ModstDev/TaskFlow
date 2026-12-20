using System.ComponentModel.DataAnnotations;
using TaskFlow.Api.Entities;

namespace TaskFlow.Api.DTOs.Tasks;

public class CreateTaskRequest
{
    [Required]
    [MaxLength(200)]
    public string Title { get; set; } = string.Empty;

    [MaxLength(2000)]
    public string Description { get; set; } = string.Empty;

    public TaskPriority Priority { get; set; } = TaskPriority.Medium;

    public DateTime? DueDate { get; set; }

    public List<int> TagIds { get; set; } = new();
}