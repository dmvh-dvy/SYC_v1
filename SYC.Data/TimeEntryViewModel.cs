namespace SYC.Data
{
    // basic viewmodel to bring data from backend to frontend (presentation)
    public class TimeEntryViewModel
    {
        // 'required' modifier indicates that the field or property it applies to must be initialized by an object initializer.
        // When an instance of this class is instantiated, compiler will warn that these properties need to be filled in.
        public required DateTime StartDate { get; set; }

        public DateTime? EndDate { get; set; }

        public TimeSpan? Duration { get; set; }

        public required Guid Nfu { get; set; }
    }
}
