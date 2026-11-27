namespace SYC.Data.ViewModels
{
    // basic viewmodel to bring data from backend to frontend (presentation)
    public class TimeEntryViewModel
    {
        public string WorkItem { get; set; } = string.Empty;

        // 'required' modifier indicates that the field or property it applies to must be initialized by an object initializer.
        // When an instance of this class is instantiated, compiler will warn that these properties need to be filled in.
        public required string StartDate { get; set; }

        public string? EndDate { get; set; } = string.Empty;

        public string? Duration { get; set; } = string.Empty;

        public required Guid Nfu { get; set; }
    }
}
