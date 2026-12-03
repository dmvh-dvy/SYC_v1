namespace SYC.Data.ViewModels
{
    // basic viewmodel to bring data from backend to frontend (presentation)
    public class TimeEntryViewModel
    {
        public string WorkItem { get; set; } = string.Empty;

        
        public string StartDate { get; set; } = string.Empty;

        
        public string? EndDate { get; set; } = string.Empty;

        
        public string? Duration { get; set; } = string.Empty;

        
        public required Guid Nfu { get; set; }
    }
}
