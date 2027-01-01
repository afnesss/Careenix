using Careenix.Business.Models;

namespace Careenix.Business.Services;

public interface ICvService
{
    Task<CvResponse> GetAsync(Guid id);
    Task<CvResponse> CreateAsync(CvModel cv);
    Task<CvResponse> UpdateAsync(Guid id, CvModel cv);
    Task RenameAsync(Guid id, string? name);
    Task DeleteAsync(Guid id);
    Task<CvResponse> DuplicateAsync(Guid id, string language);
    Task<CvResponse> OptimizeAsync(Guid id, Guid vacancyId, int matchPercent, CvModel cvModel);
    Task SetAsBaseAsync(Guid id);
    Task<BaseCvSummary[]> GetBaseListAsync();
    Task<OptimizedCvSummary[]> GetOptimizedListAsync();
}
