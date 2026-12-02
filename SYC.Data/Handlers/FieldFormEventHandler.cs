namespace SYC.Data.EventHandlers
{
    public class FieldFormChangedEventArgs : EventArgs
    {
        public string? WorkItem { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
    }

    public class FieldFormEventHandler()
    {
        public event EventHandler<FieldFormChangedEventArgs>? FieldFormChanged;

        protected virtual void OnFieldFormChanged(FieldFormChangedEventArgs e)
        {
            FieldFormChanged?.Invoke(this, e);
        }

    }
}
