using Careenix.Business.Models;

namespace Careenix.Business.Services;

public interface ICvService
{
    Task<CvModel?> GetAsync(string userId, Guid id);
    Task<CvModel> CreateAsync(string userId, CvModel cv);
    Task<CvModel?> UpdateAsync(string userId, Guid id, CvModel cv);
    Task<bool> DeleteAsync(string userId, Guid id);
    Task<BaseCvSummary[]> GetBaseListAsync(string userId);
    Task<OptimizedCvSummary[]> GetOptimizedListAsync(string userId);
}
