namespace TaskFlow.Blazor.Models.Tasks;
public sealed class CreateTaskRequest
{
    public string Title { get; set; } = "";
    public string Description { get; set; } = "";
    public string Priority { get; set; } = "Medium";
    public DateTime? DueDate { get; set; }
    public List<int> TagIds { get; set; } = [];
}
public sealed class UpdateTaskRequest
{
    public string Title { get; set; } = "";
    public string Description { get; set; } = "";
    public string Status { get; set; } = "Todo";
    public string Priority { get; set; } = "Medium";
    public DateTime? DueDate { get; set; }
    public List<int> TagIds { get; set; } = [];
}
public sealed class UpdateTaskStatusRequest
{
    public string Status { get; set; } = "Todo";
}
