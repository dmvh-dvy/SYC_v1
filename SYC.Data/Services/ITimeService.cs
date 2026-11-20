using SYC.Data.DTOs;

namespace SYC.Data.Services
{
    public interface ITimeService
    {
        Task AddTimeEntryAsync(TimeEntryAutoAddDto dto);
        Task AddTimeEntryAsync(TimeEntryManualDto dto);
        Task<IReadOnlyList<TimeEntryViewModel>> GetTimeEntriesAsync();
        Task<TimeEntryViewModel> GetTimeEntryAsync(Guid id);
        Task UpdateTimeEntryAsync(TimeEntryAutoUpdateDto dto);
    }
}