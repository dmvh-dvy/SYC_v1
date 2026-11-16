using SYC.Data.DTOs;

namespace SYC.Data.Services
{
    public interface ITimeService
    {
        Task<IReadOnlyList<TimeEntryDto>> GetTimeEntriesAsync();
        Task RegisterTimeEntryAsync(TimeEntryDto dto);
    }
}