using Microsoft.AspNetCore.Components;
using SYC.Data.DTOs;

namespace SYC.App.Components.Pages.Tracking

{
    public partial class TimeTracker
    {
        private HttpClient _http = new HttpClient();
        private bool _isAutoTracked = true;
        private bool _isTracking = false;
        private string _methodButtonLabel = string.Empty;
        private string _trackButtonLabel = string.Empty;
        private TimeSpan _stopWatchValue = new TimeSpan();
        [Parameter] public required TimeEntryDto Model { get; set; } 

        protected async override Task OnInitializedAsync()
        {
            _http.BaseAddress = new Uri("http://localhost:5039");
            _http.DefaultRequestHeaders.Add("Accept", "application/json");
            await SetNewTimeEntry();
            await SetMethodButtonLabel();
            await SetTrackButtonLabel();
            await base.OnInitializedAsync();
        }

        protected async override Task OnParametersSetAsync()
        {
            // checks if certain parameters are changed
            // if changed, this component will be rendered
            // => TO DO:
            // create separate component for table overview
            // when new entry, only refreshed table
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
            Model = new TimeEntryDto();
            Model.StartDate = DateTime.Now;
            Model.EndDate = DateTime.Now.AddHours(1);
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
                    Model.StartDate = DateTime.Now;
                }
                else
                {
                    // if already tracking,
                    // end the current tracking
                    // gather all time entry (start date, end date, duration) 
                    // and register to db
                    _isTracking = false;
                    Model.EndDate = DateTime.Now;
                    Model.Duration = _stopWatchValue;
                    //await RegisterTimeEntry(Model);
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

        private async Task RegisterTimeEntry(TimeEntryDto dto)
        {
            var result = await _http.PostAsJsonAsync("/Time/Register", dto);
        }
    }
}