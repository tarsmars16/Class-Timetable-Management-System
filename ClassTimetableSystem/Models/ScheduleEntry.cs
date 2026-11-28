namespace ClassTimetableSystem.Models;

public class ScheduleEntry
{
    public string ScheduleId { get; set; } = string.Empty;
    public string CourseCode { get; set; } = string.Empty;
    public string LecturerId { get; set; } = string.Empty;
    public string VenueId { get; set; } = string.Empty;
    public string Cohort { get; set; } = string.Empty;
    public DayOfWeek Day { get; set; }
    public TimeSpan StartTime { get; set; }
    public TimeSpan EndTime { get; set; }
    public int ExpectedStudents { get; set; }
}