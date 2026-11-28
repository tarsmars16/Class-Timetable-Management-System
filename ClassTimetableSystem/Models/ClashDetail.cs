namespace ClassTimetableSystem.Models;

public class ClashDetail
{
    public ClashType Type { get; set; }
    public string ConflictingScheduleId { get; set; } = string.Empty;
    public string Message { get; set; } = string.Empty;
}