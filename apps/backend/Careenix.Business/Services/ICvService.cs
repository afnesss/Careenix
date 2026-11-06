using Careenix.Business.Models;

namespace Careenix.Business.Services;

public interface ICvService
{
    Task<CvModel?> GetAsync(string userId);
    Task<CvModel> UpsertAsync(string userId, CvModel cv);
    Task DeleteAsync(string userId);
    Task<BaseCvSummary[]> GetBaseListAsync(string userId);
    Task<OptimizedCvSummary[]> GetOptimizedListAsync(string userId);
}