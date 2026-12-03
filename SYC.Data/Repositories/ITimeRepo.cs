using SYC.Data.Models;

namespace SYC.Data.Repositories
{
    public interface ITimeRepo
    {
        Task<IReadOnlyList<TimeEntry>> GetAllAsync();
        Task<TimeEntry> GetAsync(Guid id);
        Task CreateAsync(TimeEntry entity);
        Task UpdateAsync(TimeEntry entity);
        Task SaveAsync();
    }
}