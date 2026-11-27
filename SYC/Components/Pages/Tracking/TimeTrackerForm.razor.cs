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

        private async Task ValidateInputAsync()
        {
            // validate task title:
            //          not empty?  
            //          max length?



            // validate common date time:
            //          no dates before ....?
            //          no dates in future...?

            // validate start date

            // validate end date

            // validate if time entry already exists in list overview

            // Validate if end date is after start date

            // if new entry, round by 5 minutes

        }

        private async Task ValidateText()
        {
            
        }


        // add limitations to time registration (per day / week / month / year) ?

        // after calculation duration
        // check number unregistered hours (per day / week / month / year) ?
    }
}
