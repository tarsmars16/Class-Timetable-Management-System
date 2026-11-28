namespace ClassTimetableSystem.Models;

public class ServiceResult
{
    public bool Success { get; set; }
    public string Message { get; set; } = string.Empty;
    public List<ClashDetail> Clashes { get; set; } = new();

    public static ServiceResult Ok(string message)
    {
        return new ServiceResult
        {
            Success = true,
            Message = message
        };
    }

    public static ServiceResult Fail(string message, List<ClashDetail>? clashes = null)
    {
        return new ServiceResult
        {
            Success = false,
            Message = message,
            Clashes = clashes ?? new List<ClashDetail>()
        };
    }
}