using SYC.Data.Models;

namespace SYC.Data.Repositories
{
    public interface ITimeRepo
    {
        Task CreateAsync(TimeEntry entity);
        Task<IReadOnlyList<TimeEntry>> GetAllAsync();
        Task SaveAsync();
    }
}