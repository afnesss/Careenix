using Careenix.Business.Models;

namespace Careenix.Business.Services;

public interface ICvService
{
    Task<CvResponse> GetAsync(string userId, Guid id);
    Task<CvResponse> CreateAsync(string userId, CvModel cv);
    Task<CvResponse> UpdateAsync(string userId, Guid id, CvModel cv);
    Task RenameAsync(string userId, Guid id, string? name);
    Task DeleteAsync(string userId, Guid id);
    Task<CvResponse> DuplicateAsync(string userId, Guid id, string language);
    Task SetAsBaseAsync(string userId, Guid id);
    Task<BaseCvSummary[]> GetBaseListAsync(string userId);
    Task<OptimizedCvSummary[]> GetOptimizedListAsync(string userId);
}
