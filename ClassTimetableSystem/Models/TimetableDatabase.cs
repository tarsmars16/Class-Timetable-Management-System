namespace ClassTimetableSystem.Models;

public class TimetableDatabase
{
    public List<Course> Courses { get; set; } = new();
    public List<Lecturer> Lecturers { get; set; } = new();
    public List<Venue> Venues { get; set; } = new();
    public List<ScheduleEntry> Schedules { get; set; } = new();
}