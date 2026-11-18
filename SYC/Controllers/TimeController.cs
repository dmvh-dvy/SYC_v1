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
        [HttpGet]
        public async Task<IReadOnlyList<TimeEntryDto>> LoadAll()
        {
            return await _service.GetTimeEntriesAsync();
        }

        [HttpPost]
        public async Task Register([FromBody] TimeEntryDto dto)
        {
            await _service.RegisterTimeEntryAsync(dto);
        }
    }
}
