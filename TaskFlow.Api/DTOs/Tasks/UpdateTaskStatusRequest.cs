using TaskFlow.Api.Entities;

namespace TaskFlow.Api.DTOs.Tasks;

public class UpdateTaskStatusRequest
{
    public TaskItemStatus Status { get; set; }
}