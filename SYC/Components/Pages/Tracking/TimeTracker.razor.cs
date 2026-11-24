using SYC.Data.DTOs;
using SYC.Data.ViewModels;

namespace SYC.App.Components.Pages.Tracking
{
    public partial class TimeTracker
    {
        private HttpClient _http = new HttpClient();
        private string _taskTitle = string.Empty;
        private DateTime _startDate = DateTime.UtcNow;
        private DateTime _endDate = DateTime.UtcNow.AddHours(1);
        private IReadOnlyList<TimeEntryViewModel> _timeEntries = new List<TimeEntryViewModel>();

        public required TimeEntryManualDto Model { get; set; }

        protected async override Task OnInitializedAsync()
        {
            _http.BaseAddress = new Uri("http://localhost:5039");
            _http.DefaultRequestHeaders.Add("Accept", "application/json");
            await ResetTimeEntry();
            await GetAllTimeEntries();
            await base.OnInitializedAsync();
        }

        private async Task ResetTimeEntry()
        {
            Model = new TimeEntryManualDto();
            _startDate = DateTime.UtcNow;
            _endDate = DateTime.UtcNow.AddHours(1);
        }

        private async Task Submit()
        {
            await FillInTimeEntry();
            // validate start and end date
            await RegisterTimeEntry(Model);
        }

        private async Task FillInTimeEntry()
        {
            Model.WorkItem = _taskTitle;
            Model.StartDate = _startDate;
            Model.EndDate = _endDate;
        }

        private async Task RegisterTimeEntry(TimeEntryManualDto dto)
        {
            var result = await _http.PostAsJsonAsync("/Time/Register", dto);
        }

        private async Task GetAllTimeEntries()
        {
            var response = await _http.GetAsync("Time/LoadAll");

            response.EnsureSuccessStatusCode();

            _timeEntries = await response.Content.ReadFromJsonAsync<List<TimeEntryViewModel>>()
                ?? throw new Exception("Failed to load Time Entries");
        }
    }
}