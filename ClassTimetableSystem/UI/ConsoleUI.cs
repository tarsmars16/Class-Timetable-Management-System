using System.Globalization;
using ClassTimetableSystem.Models;
using ClassTimetableSystem.Services;

namespace ClassTimetableSystem.UI;

public class ConsoleUI
{
    private readonly TimetableService _service;

    public ConsoleUI(TimetableService service)
    {
        _service = service;
    }

    public void Run()
    {
        bool running = true;
        while (running)
        {
            Console.Clear();
            Console.WriteLine("==========================================");
            Console.WriteLine("    CLASS TIMETABLE MANAGEMENT SYSTEM     ");
            Console.WriteLine("==========================================");
            Console.WriteLine("1. Manage Courses");
            Console.WriteLine("2. Manage Lecturers");
            Console.WriteLine("3. Manage Venues");
            Console.WriteLine("4. Manage Class Schedules");
            Console.WriteLine("5. View & Filter Timetables");
            Console.WriteLine("6. Run System-Wide Clash Audit");
            Console.WriteLine("7. Load Sample Data (If Empty)");
            Console.WriteLine("0. Exit");
            Console.WriteLine("------------------------------------------");

            int choice = ReadInt("Select an option: ", 0, 7);

            switch (choice)
            {
                case 1:
                    ManageCoursesMenu();
                    break;
                case 2:
                    ManageLecturersMenu();
                    break;
                case 3:
                    ManageVenuesMenu();
                    break;
                case 4:
                    ManageSchedulesMenu();
                    break;
                case 5:
                    ViewTimetablesMenu();
                    break;
                case 6:
                    RunClashAudit();
                    break;
                case 7:
                    _service.SeedSampleData();
                    Console.WriteLine("Sample data check completed.");
                    Pause();
                    break;
                case 0:
                    running = false;
                    break;
            }
        }
    }

    private void ManageCoursesMenu()
    {
        Console.Clear();
        Console.WriteLine("--- MANAGE COURSES ---");
        Console.WriteLine("1. Add Course");
        Console.WriteLine("2. View All Courses");
        Console.WriteLine("3. Delete Course");
        Console.WriteLine("0. Back");

        int choice = ReadInt("Choice: ", 0, 3);
        switch (choice)
        {
            case 1:
                Course course = new()
                {
                    CourseCode = ReadNonEmptyString("Course Code (e.g., SEN201): "),
                    CourseTitle = ReadNonEmptyString("Course Title: "),
                    CreditUnits = ReadInt("Credit Units (1-12): ", 1, 12),
                    Cohort = ReadNonEmptyString("Student Cohort (e.g., 200L SEN): ")
                };
                PrintResult(_service.AddCourse(course));
                Pause();
                break;
            case 2:
                PrintCourses(_service.GetAllCourses());
                Pause();
                break;
            case 3:
                string code = ReadNonEmptyString("Enter Course Code to delete: ");
                PrintResult(_service.DeleteCourse(code));
                Pause();
                break;
        }
    }

    private void ManageLecturersMenu()
    {
        Console.Clear();
        Console.WriteLine("--- MANAGE LECTURERS ---");
        Console.WriteLine("1. Add Lecturer");
        Console.WriteLine("2. View All Lecturers");
        Console.WriteLine("3. Delete Lecturer");
        Console.WriteLine("0. Back");

        int choice = ReadInt("Choice: ", 0, 3);
        switch (choice)
        {
            case 1:
                Lecturer lecturer = new()
                {
                    LecturerId = ReadNonEmptyString("Lecturer ID (e.g., LEC01): "),
                    FullName = ReadNonEmptyString("Full Name: "),
                    Department = ReadNonEmptyString("Department: ")
                };
                PrintResult(_service.AddLecturer(lecturer));
                Pause();
                break;
            case 2:
                PrintLecturers(_service.GetAllLecturers());
                Pause();
                break;
            case 3:
                string id = ReadNonEmptyString("Enter Lecturer ID to delete: ");
                PrintResult(_service.DeleteLecturer(id));
                Pause();
                break;
        }
    }

    private void ManageVenuesMenu()
    {
        Console.Clear();
        Console.WriteLine("--- MANAGE VENUES ---");
        Console.WriteLine("1. Add Venue");
        Console.WriteLine("2. View All Venues");
        Console.WriteLine("3. Delete Venue");
        Console.WriteLine("0. Back");

        int choice = ReadInt("Choice: ", 0, 3);
        switch (choice)
        {
            case 1:
                Venue venue = new()
                {
                    VenueId = ReadNonEmptyString("Venue ID (e.g., LT1): "),
                    Name = ReadNonEmptyString("Venue Name: "),
                    Capacity = ReadInt("Seating Capacity: ", 1, 10000)
                };
                PrintResult(_service.AddVenue(venue));
                Pause();
                break;
            case 2:
                PrintVenues(_service.GetAllVenues());
                Pause();
                break;
            case 3:
                string id = ReadNonEmptyString("Enter Venue ID to delete: ");
                PrintResult(_service.DeleteVenue(id));
                Pause();
                break;
        }
    }

    private void ManageSchedulesMenu()
    {
        Console.Clear();
        Console.WriteLine("--- MANAGE CLASS SCHEDULES ---");
        Console.WriteLine("1. Add Schedule");
        Console.WriteLine("2. Update Schedule");
        Console.WriteLine("3. Delete Schedule");
        Console.WriteLine("0. Back");

        int choice = ReadInt("Choice: ", 0, 3);
        switch (choice)
        {
            case 1:
                ScheduleEntry newEntry = PromptForScheduleDetails();
                PrintResult(_service.AddSchedule(newEntry));
                Pause();
                break;
            case 2:
                PrintSchedules(_service.GetAllSchedules());
                string updateId = ReadNonEmptyString("Enter Schedule ID to update: ");
                ScheduleEntry updatedEntry = PromptForScheduleDetails();
                updatedEntry.ScheduleId = updateId;
                PrintResult(_service.UpdateSchedule(updatedEntry));
                Pause();
                break;
            case 3:
                PrintSchedules(_service.GetAllSchedules());
                string deleteId = ReadNonEmptyString("Enter Schedule ID to delete: ");
                PrintResult(_service.DeleteSchedule(deleteId));
                Pause();
                break;
        }
    }

    private void ViewTimetablesMenu()
    {
        Console.Clear();
        Console.WriteLine("--- VIEW & FILTER TIMETABLES ---");
        Console.WriteLine("1. View Complete Timetable");
        Console.WriteLine("2. Filter by Student Cohort");
        Console.WriteLine("3. Filter by Lecturer ID");
        Console.WriteLine("4. Filter by Venue ID");
        Console.WriteLine("5. Filter by Day of Week");
        Console.WriteLine("0. Back");

        int choice = ReadInt("Choice: ", 0, 5);
        switch (choice)
        {
            case 1:
                PrintSchedules(_service.GetAllSchedules());
                Pause();
                break;
            case 2:
                string cohort = ReadNonEmptyString("Enter Cohort (e.g., 200L SEN): ");
                PrintSchedules(_service.GetSchedulesByCohort(cohort));
                Pause();
                break;
            case 3:
                string lecturerId = ReadNonEmptyString("Enter Lecturer ID: ");
                PrintSchedules(_service.GetSchedulesByLecturer(lecturerId));
                Pause();
                break;
            case 4:
                string venueId = ReadNonEmptyString("Enter Venue ID: ");
                PrintSchedules(_service.GetSchedulesByVenue(venueId));
                Pause();
                break;
            case 5:
                DayOfWeek day = ReadDayOfWeek();
                PrintSchedules(_service.GetSchedulesByDay(day));
                Pause();
                break;
        }
    }

    private void RunClashAudit()
    {
        Console.Clear();
        Console.WriteLine("--- SYSTEM-WIDE CLASH AUDIT ---");
        List<ClashDetail> clashes = _service.AuditAllClashes();
        if (clashes.Count == 0)
        {
            Console.WriteLine("Audit Complete: Zero clashes detected across all schedules.");
        }
        else
        {
            Console.WriteLine($"Audit Complete: {clashes.Count} clash(es) found:");
            foreach (ClashDetail clash in clashes)
            {
                Console.WriteLine($"  [{clash.Type}] {clash.Message}");
            }
        }
        Pause();
    }

    private ScheduleEntry PromptForScheduleDetails()
    {
        return new ScheduleEntry
        {
            CourseCode = ReadNonEmptyString("Course Code: "),
            LecturerId = ReadNonEmptyString("Lecturer ID: "),
            VenueId = ReadNonEmptyString("Venue ID: "),
            Day = ReadDayOfWeek(),
            StartTime = ReadTimeSpan("Start Time (HH:mm, e.g., 09:00): "),
            EndTime = ReadTimeSpan("End Time (HH:mm, e.g., 11:00): "),
            ExpectedStudents = ReadInt("Expected Students: ", 1, 10000)
        };
    }

    private static void PrintCourses(List<Course> courses)
    {
        if (courses.Count == 0)
        {
            Console.WriteLine("No courses registered.");
            return;
        }

        Console.WriteLine($"\n{"Code",-10} {"Title",-30} {"Units",-7} {"Cohort",-15}");
        Console.WriteLine(new string('-', 65));
        foreach (Course c in courses)
        {
            Console.WriteLine($"{c.CourseCode,-10} {c.CourseTitle,-30} {c.CreditUnits,-7} {c.Cohort,-15}");
        }
    }

    private static void PrintLecturers(List<Lecturer> lecturers)
    {
        if (lecturers.Count == 0)
        {
            Console.WriteLine("No lecturers registered.");
            return;
        }

        Console.WriteLine($"\n{"ID",-10} {"Full Name",-28} {"Department",-25}");
        Console.WriteLine(new string('-', 65));
        foreach (Lecturer l in lecturers)
        {
            Console.WriteLine($"{l.LecturerId,-10} {l.FullName,-28} {l.Department,-25}");
        }
    }

    private static void PrintVenues(List<Venue> venues)
    {
        if (venues.Count == 0)
        {
            Console.WriteLine("No venues registered.");
            return;
        }

        Console.WriteLine($"\n{"ID",-10} {"Venue Name",-30} {"Capacity",-10}");
        Console.WriteLine(new string('-', 52));
        foreach (Venue v in venues)
        {
            Console.WriteLine($"{v.VenueId,-10} {v.Name,-30} {v.Capacity,-10}");
        }
    }

    private static void PrintSchedules(List<ScheduleEntry> schedules)
    {
        if (schedules.Count == 0)
        {
            Console.WriteLine("No schedules found.");
            return;
        }

        Console.WriteLine($"\n{"ID",-8} {"Day",-11} {"Time",-13} {"Course",-9} {"Cohort",-12} {"Lecturer",-10} {"Venue",-8} {"Size",-5}");
        Console.WriteLine(new string('-', 82));
        foreach (ScheduleEntry s in schedules)
        {
            string time = $"{s.StartTime:hh\\:mm}-{s.EndTime:hh\\:mm}";
            Console.WriteLine($"{s.ScheduleId,-8} {s.Day,-11} {time,-13} {s.CourseCode,-9} {s.Cohort,-12} {s.LecturerId,-10} {s.VenueId,-8} {s.ExpectedStudents,-5}");
        }
    }

    private static void PrintResult(ServiceResult result)
    {
        Console.WriteLine($"\n{(result.Success ? "[SUCCESS]" : "[ERROR]")} {result.Message}");
        foreach (ClashDetail clash in result.Clashes)
        {
            Console.WriteLine($"  -> [{clash.Type}] {clash.Message}");
        }
    }

    private static string ReadNonEmptyString(string prompt)
    {
        while (true)
        {
            Console.Write(prompt);
            string? input = Console.ReadLine();
            if (!string.IsNullOrWhiteSpace(input))
            {
                return input.Trim();
            }
            Console.WriteLine("Input cannot be empty. Please try again.");
        }
    }

    private static int ReadInt(string prompt, int min, int max)
    {
        while (true)
        {
            Console.Write(prompt);
            if (int.TryParse(Console.ReadLine(), out int value) && value >= min && value <= max)
            {
                return value;
            }
            Console.WriteLine($"Please enter a valid number between {min} and {max}.");
        }
    }

    private static DayOfWeek ReadDayOfWeek()
    {
        Console.WriteLine("Days: 1=Monday, 2=Tuesday, 3=Wednesday, 4=Thursday, 5=Friday, 6=Saturday");
        int dayNum = ReadInt("Select Day (1-6): ", 1, 6);
        return (DayOfWeek)dayNum;
    }

    private static TimeSpan ReadTimeSpan(string prompt)
    {
        while (true)
        {
            Console.Write(prompt);
            string? input = Console.ReadLine();
            if (TimeSpan.TryParseExact(input?.Trim(), @"hh\:mm", CultureInfo.InvariantCulture, out TimeSpan result) ||
                TimeSpan.TryParseExact(input?.Trim(), @"h\:mm", CultureInfo.InvariantCulture, out result))
            {
                return result;
            }
            Console.WriteLine("Invalid time format. Use 24-hour HH:mm format (e.g., 08:30 or 14:00).");
        }
    }

    private static void Pause()
    {
        Console.WriteLine("\nPress any key to continue...");
        Console.ReadKey(true);
    }
}