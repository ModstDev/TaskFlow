using TaskFlow.Api.DTOs.Tasks;
using TaskFlow.Api.Entities;

namespace TaskFlow.Api.Services;

public interface ITaskService
{
    Task<PagedTaskResponse> GetAllAsync(TaskQueryRequest request);
    Task<TaskItem?> GetByIdAsync(int id);
    Task<TaskItem> CreateAsync(CreateTaskRequest request);
    Task<TaskItem?> UpdateAsync(int id, UpdateTaskRequest request);
    Task<TaskItem?> UpdateStatusAsync(int id, UpdateTaskStatusRequest request);
    Task<bool> DeleteAsync(int id);
}