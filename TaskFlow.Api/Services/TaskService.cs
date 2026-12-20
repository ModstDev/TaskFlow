using Microsoft.EntityFrameworkCore;
using TaskFlow.Api.Data;
using TaskFlow.Api.DTOs.Tasks;
using TaskFlow.Api.Entities;
using TaskFlow.Api.DTOs.Tags;

namespace TaskFlow.Api.Services;

public class TaskService : ITaskService
{
    private readonly TaskFlowDbContext _db;

    private readonly ICurrentUser _currentUser;

    public TaskService(
        TaskFlowDbContext db,
        ICurrentUser currentUser)
    {
        _db = db;
        _currentUser = currentUser;
    }


    public async Task<PagedTaskResponse> GetAllAsync(TaskQueryRequest request)
    {
        // Start with tasks belonging to the authenticated user.
        IQueryable<TaskItem> query = _db.Tasks
            .AsNoTracking()
            .Include(t => t.Tags)
            .Where(t => t.UserId == _currentUser.UserId);

        // Apply filters.
        if (request.Status.HasValue)
        {
            query = query.Where(t => t.Status == request.Status.Value);
        }

        if (request.Priority.HasValue)
        {
            query = query.Where(t => t.Priority == request.Priority.Value);
        }

        if (!string.IsNullOrWhiteSpace(request.Search))
        {
            var searchTerm = request.Search.Trim();

            query = query.Where(t =>
                t.Title.Contains(searchTerm) ||
                t.Description.Contains(searchTerm));
        }

        // Count matching tasks before pagination.
        var totalCount = await query.CountAsync();

        // Apply sorting.
        query = request.SortBy.ToLowerInvariant() switch
        {
            "title" => request.SortDescending
                ? query.OrderByDescending(t => t.Title).ThenBy(t => t.Id)
                : query.OrderBy(t => t.Title).ThenBy(t => t.Id),

            "duedate" => request.SortDescending
                ? query.OrderByDescending(t => t.DueDate).ThenBy(t => t.Id)
                : query.OrderBy(t => t.DueDate).ThenBy(t => t.Id),

            "priority" => request.SortDescending
                ? query.OrderByDescending(t => t.Priority).ThenBy(t => t.Id)
                : query.OrderBy(t => t.Priority).ThenBy(t => t.Id),

            "createdat" => request.SortDescending
                ? query.OrderByDescending(t => t.CreatedAt).ThenBy(t => t.Id)
                : query.OrderBy(t => t.CreatedAt).ThenBy(t => t.Id),

            _ => throw new ArgumentException("Unsupported sort field.")
        };

        // Apply pagination.
        var tasks = await query
            .Skip((request.Page - 1) * request.PageSize)
            .Take(request.PageSize)
            .ToListAsync();

        // Construct response.
        return new PagedTaskResponse
        {
            Items = tasks.Select(t => new TaskResponse
            {
                Id = t.Id,
                Title = t.Title,
                Description = t.Description,
                Status = t.Status,
                Priority = t.Priority,
                DueDate = t.DueDate,
                CreatedAt = t.CreatedAt,
                UpdatedAt = t.UpdatedAt,
                Tags = t.Tags.Select(tag => new TagResponse
                {
                    Id = tag.Id,
                    Name = tag.Name
                }).ToList()
            }).ToList(),

            Page = request.Page,
            PageSize = request.PageSize,
            TotalCount = totalCount,
            TotalPages = (int)Math.Ceiling(
                totalCount / (double)request.PageSize),

            HasPreviousPage = request.Page > 1,
            HasNextPage = request.Page < Math.Ceiling(
                totalCount / (double)request.PageSize)
        };
    }


    public async Task<TaskItem?> GetByIdAsync(int id)
    {
        return await _db.Tasks
            .Include(t => t.Tags)
            .FirstOrDefaultAsync(t =>
                t.Id == id &&
                t.UserId == _currentUser.UserId);
    }

    public async Task<TaskItem> CreateAsync(CreateTaskRequest request)
    {
        var tags = await GetUserTagsAsync(request.TagIds);

        var now = DateTime.UtcNow;

        var task = new TaskItem
        {
            Title = request.Title,
            Description = request.Description,
            Priority = request.Priority,
            DueDate = request.DueDate,
            Status = TaskItemStatus.Todo,
            CreatedAt = now,
            UpdatedAt = now,
            UserId = _currentUser.UserId,
            Tags = tags
        };

        _db.Tasks.Add(task);

        await _db.SaveChangesAsync();

        return task;
    }

    public async Task<TaskItem?> UpdateAsync(
    int id,
    UpdateTaskRequest request)
    {
        var task = await _db.Tasks
            .Include(t => t.Tags)
            .FirstOrDefaultAsync(t =>
                 t.Id == id && t.UserId == _currentUser.UserId);

        if (task is null)
        {
            return null;
        }

        var tags = await GetUserTagsAsync(request.TagIds);

        task.Title = request.Title;
        task.Description = request.Description;
        task.Status = request.Status;
        task.Priority = request.Priority;
        task.DueDate = request.DueDate;
        task.UpdatedAt = DateTime.UtcNow;
        task.Tags = tags;

        await _db.SaveChangesAsync();

        return task;
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var task = await _db.Tasks
            .FirstOrDefaultAsync(t =>
                t.Id == id &&
                t.UserId == _currentUser.UserId);

        if (task is null)
        {
            return false;
        }

        _db.Tasks.Remove(task);

        await _db.SaveChangesAsync();

        return true;
    }

    public async Task<TaskItem?> UpdateStatusAsync(
    int id,
    UpdateTaskStatusRequest request)
    {
        var task = await _db.Tasks
            .Include(t => t.Tags)
            .FirstOrDefaultAsync(t =>
                t.Id == id && t.UserId == _currentUser.UserId);
        if (task is null)
        {
            return null;
        }

        task.Status = request.Status;
        task.UpdatedAt = DateTime.UtcNow;

        await _db.SaveChangesAsync();

        return task;
    }

    private async Task<List<Tag>> GetUserTagsAsync(List<int> tagIds)
    {
        var uniqueTagIds = tagIds.Distinct().ToList();

        var tags = await _db.Tags
            .Where(t =>
                uniqueTagIds.Contains(t.Id) &&
                t.UserId == _currentUser.UserId)
            .ToListAsync();

        if (tags.Count != uniqueTagIds.Count)
        {
            throw new ArgumentException(
                "One or more tags do not exist or do not belong to the current user.");
        }

        return tags;
    }
}