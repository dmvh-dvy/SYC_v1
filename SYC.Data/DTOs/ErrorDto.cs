namespace SYC.Data.DTOs
{
    public class ErrorDto : IError
    {
        public string? Title { get; set; }
        public string[]? Message { get; set; }
    }
}
