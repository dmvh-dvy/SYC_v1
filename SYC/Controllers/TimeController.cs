using Microsoft.AspNetCore.Mvc;
using SYC.Data.DTOs;
using SYC.Data.Services;

namespace SYC.App.Controllers
{
    [ApiController]
    [Route("[controller]/[action]")]

    // TODO: add Authorization
    public class TimeController(ITimeService _service) : ControllerBase
    {
        public async Task<IReadOnlyList<TimeEntryDto>> LoadAllTimeEntriesAsync()
        {
            return await _service.GetTimeEntriesAsync();
        }

        public async Task RegisterTimeEntryAsync(TimeEntryDto dto)
        {
            await _service.RegisterTimeEntryAsync(dto);
        }
    }
}
