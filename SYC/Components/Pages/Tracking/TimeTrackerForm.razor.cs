
using Microsoft.AspNetCore.Components;
using SYC.Data.DTOs;

namespace SYC.App.Components.Pages.Tracking
{
    public partial class TimeTrackerForm
    {
        [Parameter] 
        public EventCallback<TimeEntryManualDto> OnTimeEntrySubmit { get; set; }
        private TimeEntryManualDto? Model { get; set; }


        protected async override Task OnInitializedAsync()
        {
            await ResetTimeEntry();
            await base.OnInitializedAsync();
        }

        private async Task Submit()
        {
          await OnTimeEntrySubmit.InvokeAsync(Model);
        }

        private async Task ResetTimeEntry()
        {
            Model = new TimeEntryManualDto
            {
                WorkItem = string.Empty,
                StartDate = DateTime.UtcNow,
                EndDate = DateTime.UtcNow.AddHours(1)
            };
        }
    }
}
