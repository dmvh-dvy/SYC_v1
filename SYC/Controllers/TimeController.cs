using Microsoft.AspNetCore.Mvc;
using SYC.Data.DTOs;
using SYC.Data.Services;
using SYC.Data.Utilities;
using SYC.Data.ViewModels;

namespace SYC.App.Controllers
{
    [ApiController]
    [Route("[controller]/[action]")]

    public class TimeController(ITimeService _service) : ControllerBase
    {
        [HttpGet]
        public async Task<IReadOnlyList<TimeEntryViewModel>> LoadAll()
        {
            return await _service.GetTimeEntriesAsync();
        }

        [HttpPost]
        [TimeValidation]
        public async Task Register([FromBody] TimeEntryManualDto dto)
        {
            if (!ModelState.IsValid)
            {
                BadRequest(ModelState);
            }


            await _service.AddTimeEntryAsync(dto);
        }
    }
}
