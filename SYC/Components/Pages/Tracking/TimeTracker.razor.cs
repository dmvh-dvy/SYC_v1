using Microsoft.AspNetCore.Components;
using SYC.Data.DTOs;

namespace SYC.App.Components.Pages.Tracking
{
    public partial class TimeTracker
    {
        private HttpClient _http = new HttpClient();
        private bool _isAutoTracked = false;
        private bool _isTracking = false;
        private string _methodButtonLabel = string.Empty;
        private string _trackButtonLabel = string.Empty;
        private DateOnly _startDate = DateOnly.FromDateTime(DateTime.Today);
        private TimeOnly _startTime = TimeOnly.FromDateTime(DateTime.UtcNow);
        private DateOnly _endDate = DateOnly.FromDateTime(DateTime.Today);
        private TimeOnly _endTime = TimeOnly.FromDateTime(DateTime.UtcNow);
        private TimeSpan _stopWatchValue = new TimeSpan();
        

        // manual time tracking
        [Parameter] public required TimeEntryManualDto Model { get; set; } 

        // auto time tracking

        // ...


        protected async override Task OnInitializedAsync()
        {
            _http.BaseAddress = new Uri("http://localhost:5039");
            _http.DefaultRequestHeaders.Add("Accept", "application/json");
            await SetNewTimeEntry();
            await SetMethodButtonLabel();
            await SetTrackButtonLabel();
            await base.OnInitializedAsync();
        }

        /// <summary>
        /// depending on selected track method, will set text label on button
        /// </summary>
        /// <returns></returns>
        private async Task SetMethodButtonLabel()
        {
            _methodButtonLabel = _isAutoTracked ? "Auto" : "Manual";
        }

        /// <summary>
        /// depending on time tracking status, will set text label on button
        /// </summary>
        /// <returns></returns>
        private async Task SetTrackButtonLabel()
        {
            _trackButtonLabel = _isTracking ? "Stop" : "Start";
        }

        /// <summary>
        /// Switches between Auto and manual Time tracking
        /// </summary>
        /// <returns></returns>
        private async Task SwitchTrackMethod()
        {
            _isAutoTracked = !_isAutoTracked;
            await SetMethodButtonLabel();
        }

        private async Task SetNewTimeEntry()
        {
            Model = new TimeEntryManualDto();
            _startDate = DateOnly.FromDateTime(DateTime.Today);
            _startTime = TimeOnly.FromDateTime(DateTime.UtcNow);

            _endDate = DateOnly.FromDateTime(DateTime.Today);
            _endTime = TimeOnly.FromDateTime(DateTime.UtcNow);

        }
       
        /// <summary>
        /// Starts or stops time tracking based on time tracking status
        /// </summary>
        /// <returns></returns>
        private async Task StopWatch()
        {
            // auto tracking is required
            if (_isAutoTracked)
            {
                // if tracking is not started, 
                // start tracking from now
                if (!_isTracking)
                {
                    _isTracking = true;
                    //Model.StartDate = DateTime.UtcNow;
                }
                else
                {
                    // if already tracking,
                    // end the current tracking
                    // gather all time entry (start date, end date, duration) 
                    // and register to db
                    _isTracking = false;
                    //Model.EndDate = DateTime.UtcNow;
                    //Model.Duration = _stopWatchValue;
                }

                // change text label on action button depending on time tracking state
                await SetTrackButtonLabel();

                while (_isTracking)
                {
                    await Task.Delay(1000);
                    if (_isTracking)
                    {
                        // visualize stopwatch by adding 1 second at a time
                        _stopWatchValue = _stopWatchValue.Add(new TimeSpan(0, 0, 1));
                        StateHasChanged();
                    }
                }
            }
        }

        private async Task Submit()
        {
            // validate start and end date
            await RegisterTimeEntry(Model);
        }

        private async Task RegisterTimeEntry(TimeEntryManualDto dto)
        {
            var result = await _http.PostAsJsonAsync("/Time/Register", dto);
        }

        private async Task FillInTimeEntry()
        {

        }
    }
}