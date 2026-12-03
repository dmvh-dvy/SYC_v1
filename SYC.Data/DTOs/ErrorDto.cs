namespace SYC.Data.DTOs
{
    public sealed class ErrorDto : IError
    {
        public string? Title { get; set; }
        public string[]? Message { get; set; }
    }
}
