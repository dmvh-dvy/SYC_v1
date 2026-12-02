using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Forms;
using SYC.Data.DTOs;
using SYC.Data.EventHandlers;

namespace SYC.App.Components.Pages.Tracking
{
    public partial class TimeTrackerForm
    {
        [Parameter] public EventCallback<TimeEntryManualDto> OnTimeEntrySubmit { get; set; }
        [SupplyParameterFromForm] private TimeEntryManualDto? Model { get; set; }
        [CascadingParameter] public EditContext? EditContext {  get; set; }

        public required FieldFormEventHandler FieldFormEventHandler { get; set; }

        protected async override Task OnInitializedAsync()
        {
            await ResetTimeEntry();
            EditContext = new EditContext(Model!);
            FieldFormEventHandler = new FieldFormEventHandler();
            FieldFormEventHandler.FieldFormChanged += OnFieldChanged;
        }


        private async Task Submit()
        {
            if (EditContext!.Validate())
            {
                await OnTimeEntrySubmit.InvokeAsync(Model);
            }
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

        private void OnFieldChanged(object? sender, FieldFormChangedEventArgs e)
        {
            Model!.WorkItem = e.WorkItem?.ToString();
            EditContext?.NotifyFieldChanged(new FieldIdentifier(Model, nameof(Model.WorkItem)));
        }
    }
}
