namespace ClassTimetableSystem.Models;

public class Course
{
    public string CourseCode { get; set; } = string.Empty;
    public string CourseTitle { get; set; } = string.Empty;
    public int CreditUnits { get; set; }
    public string Cohort { get; set; } = string.Empty;
}