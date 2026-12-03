using SYC.Data.DTOs;
using SYC.Data.ViewModels;

namespace SYC.App.Components.Pages.Tracking
{
    public partial class TimeTracker
    {
        private HttpClient _http = new HttpClient();
        private IReadOnlyList<TimeEntryViewModel> _timeEntries = new List<TimeEntryViewModel>();

        protected async override Task OnInitializedAsync()
        {
            _http.BaseAddress = new Uri("http://localhost:5039");
            _http.DefaultRequestHeaders.Add("Accept", "application/json");
        }

        protected async override Task OnParametersSetAsync()
        {
            await GetAllTimeEntries();
        }
       
        private async Task RegisterTimeEntry(TimeEntryDto dto)
        {
            var result = await _http.PostAsJsonAsync("/Time/Register", dto);

            if (result.IsSuccessStatusCode)
            {
                await GetAllTimeEntries();
            }
        }

        private async Task GetAllTimeEntries()
        {
            var response = await _http.GetAsync("Time/LoadAlls");
            response.EnsureSuccessStatusCode();

            _timeEntries = await response.Content.ReadFromJsonAsync<List<TimeEntryViewModel>>()
                ?? throw new Exception("Failed to load Time Entries");
        }
    }
}