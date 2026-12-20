using TaskFlow.Api.DTOs.Tags;

namespace TaskFlow.Api.Services;

public interface ITagService
{
    Task<TagResponse?> CreateAsync(CreateTagRequest request);
    Task<List<TagResponse>> GetAllAsync();
    Task<bool> DeleteAsync(int id);
}