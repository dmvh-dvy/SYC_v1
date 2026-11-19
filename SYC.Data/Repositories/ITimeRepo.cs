using SYC.Data.Models;

namespace SYC.Data.Repositories
{
    public interface ITimeRepo
    {
        Task CreateAsync(TimeEntry entity);
        Task<IReadOnlyList<TimeEntry>> GetAllAsync();
        Task<TimeEntry> GetAsync(Guid id);
        Task SaveAsync();
        Task UpdateAsync(TimeEntry entity);
    }
}