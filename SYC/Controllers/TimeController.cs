using Microsoft.AspNetCore.Mvc;
using SYC.Data.DTOs;
using SYC.Data.Services;
using SYC.Data.ViewModels;

namespace SYC.App.Controllers
{
    [ApiController]
    [Route("[controller]/[action]")]

    // TODO: add Authorization
    public class TimeController(ITimeService _service) : ControllerBase
    {
        [HttpGet]
        public async Task<IReadOnlyList<TimeEntryViewModel>> LoadAll()
        {
            return await _service.GetTimeEntriesAsync();
        }

        [HttpPost]
        public async Task Register([FromBody] TimeEntryManualDto dto)
        {
            await _service.AddTimeEntryAsync(dto);
        }

        // post 

        // separate method for add and update for auto tracking?
    
    }
}
