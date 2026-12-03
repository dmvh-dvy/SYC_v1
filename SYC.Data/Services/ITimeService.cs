using SYC.Data.DTOs;
using SYC.Data.ViewModels;

namespace SYC.Data.Services
{
    public interface ITimeService
    {
        Task<TimeEntryViewModel> GetTimeEntryAsync(Guid id);
        Task<IReadOnlyList<TimeEntryViewModel>> GetTimeEntriesAsync();
        Task AddTimeEntryAsync(TimeEntryDto dto);
    }
}