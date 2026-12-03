using SYC.Data.DTOs;
using SYC.Data.Repositories;
using SYC.Data.Utilities;
using SYC.Data.ViewModels;

namespace SYC.Data.Services
{
    public sealed class TimeService(ITimeRepo _repo) : ITimeService
    {
        // get all time registries for presentation overview
        public async Task<IReadOnlyList<TimeEntryViewModel>> GetTimeEntriesAsync()
        {
            var timeEntries = await _repo.GetAllAsync();

            return await timeEntries.ToVmListAsync();
        }

        // get existing time entry by unique id
        public async Task<TimeEntryViewModel> GetTimeEntryAsync(Guid id)
        {
            var timeEntry = await _repo.GetAsync(id);

            return await timeEntry.ToVmAsync();
        }

        public async Task AddTimeEntryAsync(TimeEntryDto dto)
        {
            // map dto to model
            var timeEntry = await TimeMapper.ToEntityAsync(dto);

            // add newly created time entry and save to db
            await _repo.CreateAsync(timeEntry);
            await _repo.SaveAsync();
        }
    }
}