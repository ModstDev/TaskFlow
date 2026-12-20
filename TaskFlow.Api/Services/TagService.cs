using Microsoft.EntityFrameworkCore;
using TaskFlow.Api.Data;
using TaskFlow.Api.DTOs.Tags;
using TaskFlow.Api.Entities;

namespace TaskFlow.Api.Services;

public class TagService : ITagService
{
    private readonly TaskFlowDbContext _db;
    private readonly ICurrentUser _currentUser;

    public TagService(
        TaskFlowDbContext db,
        ICurrentUser currentUser)
    {
        _db = db;
        _currentUser = currentUser;
    }

    public async Task<TagResponse?> CreateAsync(CreateTagRequest request)
    {
        var name = request.Name.Trim();

        var alreadyExists = await _db.Tags.AnyAsync(t =>
            t.UserId == _currentUser.UserId &&
            t.Name == name);

        if (alreadyExists)
        {
            return null;
        }

        var tag = new Tag
        {
            Name = name,
            UserId = _currentUser.UserId
        };

        _db.Tags.Add(tag);
        await _db.SaveChangesAsync();

        return new TagResponse
        {
            Id = tag.Id,
            Name = tag.Name
        };
    }

    public async Task<List<TagResponse>> GetAllAsync()
    {
        return await _db.Tags
            .AsNoTracking()
            .Where(t => t.UserId == _currentUser.UserId)
            .OrderBy(t => t.Name)
            .Select(t => new TagResponse
            {
                Id = t.Id,
                Name = t.Name
            })
            .ToListAsync();
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var tag = await _db.Tags
            .Include(t => t.Tasks)
            .FirstOrDefaultAsync(t =>
                t.Id == id &&
                t.UserId == _currentUser.UserId);

        if (tag is null)
        {
            return false;
        }

        tag.Tasks.Clear();

        _db.Tags.Remove(tag);

        await _db.SaveChangesAsync();

        return true;
    }
}