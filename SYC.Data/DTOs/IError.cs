namespace SYC.Data.DTOs
{
    public interface IError
    {
        string? Title { get; set; }
        string[]? Message { get; set; }
    }
}