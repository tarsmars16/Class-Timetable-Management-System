using ClassTimetableSystem.Data;
using ClassTimetableSystem.Models;

namespace ClassTimetableSystem.Services;

public class TimetableService
{
    private readonly IDataRepository _repository;
    private readonly ClashDetector _clashDetector;
    private readonly TimetableDatabase _database;

    private static readonly TimeSpan EarliestAllowedTime = TimeSpan.FromHours(7);
    private static readonly TimeSpan LatestAllowedTime = TimeSpan.FromHours(21);

    public TimetableService(IDataRepository repository, ClashDetector clashDetector)
    {
        _repository = repository;
        _clashDetector = clashDetector;
        _database = _repository.Load();
    }

    public List<Course> GetAllCourses() => _database.Courses.OrderBy(c => c.CourseCode).ToList();
    public List<Lecturer> GetAllLecturers() => _database.Lecturers.OrderBy(l => l.LecturerId).ToList();
    public List<Venue> GetAllVenues() => _database.Venues.OrderBy(v => v.VenueId).ToList();

    public ServiceResult AddCourse(Course course)
    {
        if (string.IsNullOrWhiteSpace(course.CourseCode) ||
            string.IsNullOrWhiteSpace(course.CourseTitle) ||
            string.IsNullOrWhiteSpace(course.Cohort))
        {
            return ServiceResult.Fail("Course code, title, and cohort are required.");
        }

        if (course.CreditUnits <= 0 || course.CreditUnits > 12)
        {
            return ServiceResult.Fail("Credit units must be between 1 and 12.");
        }

        course.CourseCode = course.CourseCode.Trim().ToUpperInvariant();
        course.CourseTitle = course.CourseTitle.Trim();
        course.Cohort = course.Cohort.Trim();

        if (_database.Courses.Any(c => c.CourseCode.Equals(course.CourseCode, StringComparison.OrdinalIgnoreCase)))
        {
            return ServiceResult.Fail($"Course '{course.CourseCode}' already exists.");
        }

        _database.Courses.Add(course);
        _repository.Save(_database);
        return ServiceResult.Ok($"Course '{course.CourseCode}' added successfully.");
    }

    public ServiceResult DeleteCourse(string courseCode)
    {
        Course? course = _database.Courses.FirstOrDefault(c =>
            c.CourseCode.Equals(courseCode.Trim(), StringComparison.OrdinalIgnoreCase));

        if (course == null)
        {
            return ServiceResult.Fail($"Course '{courseCode}' not found.");
        }

        if (_database.Schedules.Any(s => s.CourseCode.Equals(course.CourseCode, StringComparison.OrdinalIgnoreCase)))
        {
            return ServiceResult.Fail($"Cannot delete course '{course.CourseCode}' because it is assigned to active schedules.");
        }

        _database.Courses.Remove(course);
        _repository.Save(_database);
        return ServiceResult.Ok($"Course '{course.CourseCode}' deleted.");
    }

    public ServiceResult AddLecturer(Lecturer lecturer)
    {
        if (string.IsNullOrWhiteSpace(lecturer.LecturerId) ||
            string.IsNullOrWhiteSpace(lecturer.FullName) ||
            string.IsNullOrWhiteSpace(lecturer.Department))
        {
            return ServiceResult.Fail("Lecturer ID, full name, and department are required.");
        }

        lecturer.LecturerId = lecturer.LecturerId.Trim().ToUpperInvariant();
        lecturer.FullName = lecturer.FullName.Trim();
        lecturer.Department = lecturer.Department.Trim();

        if (_database.Lecturers.Any(l => l.LecturerId.Equals(lecturer.LecturerId, StringComparison.OrdinalIgnoreCase)))
        {
            return ServiceResult.Fail($"Lecturer '{lecturer.LecturerId}' already exists.");
        }

        _database.Lecturers.Add(lecturer);
        _repository.Save(_database);
        return ServiceResult.Ok($"Lecturer '{lecturer.FullName}' ({lecturer.LecturerId}) added successfully.");
    }

    public ServiceResult DeleteLecturer(string lecturerId)
    {
        Lecturer? lecturer = _database.Lecturers.FirstOrDefault(l =>
            l.LecturerId.Equals(lecturerId.Trim(), StringComparison.OrdinalIgnoreCase));

        if (lecturer == null)
        {
            return ServiceResult.Fail($"Lecturer '{lecturerId}' not found.");
        }

        if (_database.Schedules.Any(s => s.LecturerId.Equals(lecturer.LecturerId, StringComparison.OrdinalIgnoreCase)))
        {
            return ServiceResult.Fail($"Cannot delete lecturer '{lecturer.LecturerId}' because they are assigned to active schedules.");
        }

        _database.Lecturers.Remove(lecturer);
        _repository.Save(_database);
        return ServiceResult.Ok($"Lecturer '{lecturer.LecturerId}' deleted.");
    }

    public ServiceResult AddVenue(Venue venue)
    {
        if (string.IsNullOrWhiteSpace(venue.VenueId) || string.IsNullOrWhiteSpace(venue.Name))
        {
            return ServiceResult.Fail("Venue ID and name are required.");
        }

        if (venue.Capacity <= 0)
        {
            return ServiceResult.Fail("Venue capacity must be greater than zero.");
        }

        venue.VenueId = venue.VenueId.Trim().ToUpperInvariant();
        venue.Name = venue.Name.Trim();

        if (_database.Venues.Any(v => v.VenueId.Equals(venue.VenueId, StringComparison.OrdinalIgnoreCase)))
        {
            return ServiceResult.Fail($"Venue '{venue.VenueId}' already exists.");
        }

        _database.Venues.Add(venue);
        _repository.Save(_database);
        return ServiceResult.Ok($"Venue '{venue.Name}' ({venue.VenueId}) added successfully.");
    }

    public ServiceResult DeleteVenue(string venueId)
    {
        Venue? venue = _database.Venues.FirstOrDefault(v =>
            v.VenueId.Equals(venueId.Trim(), StringComparison.OrdinalIgnoreCase));

        if (venue == null)
        {
            return ServiceResult.Fail($"Venue '{venueId}' not found.");
        }

        if (_database.Schedules.Any(s => s.VenueId.Equals(venue.VenueId, StringComparison.OrdinalIgnoreCase)))
        {
            return ServiceResult.Fail($"Cannot delete venue '{venue.VenueId}' because it is assigned to active schedules.");
        }

        _database.Venues.Remove(venue);
        _repository.Save(_database);
        return ServiceResult.Ok($"Venue '{venue.VenueId}' deleted.");
    }

    public ServiceResult AddSchedule(ScheduleEntry entry)
    {
        ServiceResult validation = ValidateScheduleInputs(entry, out Course? course, out Venue? venue);
        if (!validation.Success)
        {
            return validation;
        }

        entry.CourseCode = course!.CourseCode;
        entry.Cohort = course.Cohort;
        entry.LecturerId = entry.LecturerId.Trim().ToUpperInvariant();
        entry.VenueId = venue!.VenueId;
        entry.ScheduleId = GenerateNextScheduleId();

        List<ClashDetail> clashes = _clashDetector.DetectClashes(entry, _database.Schedules, venue);
        if (clashes.Count > 0)
        {
            return ServiceResult.Fail($"Schedule rejected due to {clashes.Count} clash(es).", clashes);
        }

        _database.Schedules.Add(entry);
        _repository.Save(_database);
        return ServiceResult.Ok($"Schedule '{entry.ScheduleId}' created successfully.");
    }

    public ServiceResult UpdateSchedule(ScheduleEntry updatedEntry)
    {
        ScheduleEntry? existing = _database.Schedules.FirstOrDefault(s =>
            s.ScheduleId.Equals(updatedEntry.ScheduleId.Trim(), StringComparison.OrdinalIgnoreCase));

        if (existing == null)
        {
            return ServiceResult.Fail($"Schedule '{updatedEntry.ScheduleId}' not found.");
        }

        ServiceResult validation = ValidateScheduleInputs(updatedEntry, out Course? course, out Venue? venue);
        if (!validation.Success)
        {
            return validation;
        }

        updatedEntry.ScheduleId = existing.ScheduleId;
        updatedEntry.CourseCode = course!.CourseCode;
        updatedEntry.Cohort = course.Cohort;
        updatedEntry.LecturerId = updatedEntry.LecturerId.Trim().ToUpperInvariant();
        updatedEntry.VenueId = venue!.VenueId;

        List<ClashDetail> clashes = _clashDetector.DetectClashes(updatedEntry, _database.Schedules, venue);
        if (clashes.Count > 0)
        {
            return ServiceResult.Fail($"Update rejected due to {clashes.Count} clash(es).", clashes);
        }

        existing.CourseCode = updatedEntry.CourseCode;
        existing.Cohort = updatedEntry.Cohort;
        existing.LecturerId = updatedEntry.LecturerId;
        existing.VenueId = updatedEntry.VenueId;
        existing.Day = updatedEntry.Day;
        existing.StartTime = updatedEntry.StartTime;
        existing.EndTime = updatedEntry.EndTime;
        existing.ExpectedStudents = updatedEntry.ExpectedStudents;

        _repository.Save(_database);
        return ServiceResult.Ok($"Schedule '{existing.ScheduleId}' updated successfully.");
    }

    public ServiceResult DeleteSchedule(string scheduleId)
    {
        ScheduleEntry? existing = _database.Schedules.FirstOrDefault(s =>
            s.ScheduleId.Equals(scheduleId.Trim(), StringComparison.OrdinalIgnoreCase));

        if (existing == null)
        {
            return ServiceResult.Fail($"Schedule '{scheduleId}' not found.");
        }

        _database.Schedules.Remove(existing);
        _repository.Save(_database);
        return ServiceResult.Ok($"Schedule '{existing.ScheduleId}' deleted.");
    }

    public List<ScheduleEntry> GetAllSchedules()
    {
        return SortSchedules(_database.Schedules);
    }

    public List<ScheduleEntry> GetSchedulesByCohort(string cohort)
    {
        return SortSchedules(_database.Schedules.Where(s =>
            s.Cohort.Equals(cohort.Trim(), StringComparison.OrdinalIgnoreCase)));
    }

    public List<ScheduleEntry> GetSchedulesByLecturer(string lecturerId)
    {
        return SortSchedules(_database.Schedules.Where(s =>
            s.LecturerId.Equals(lecturerId.Trim(), StringComparison.OrdinalIgnoreCase)));
    }

    public List<ScheduleEntry> GetSchedulesByVenue(string venueId)
    {
        return SortSchedules(_database.Schedules.Where(s =>
            s.VenueId.Equals(venueId.Trim(), StringComparison.OrdinalIgnoreCase)));
    }

    public List<ScheduleEntry> GetSchedulesByDay(DayOfWeek day)
    {
        return SortSchedules(_database.Schedules.Where(s => s.Day == day));
    }

    public List<ClashDetail> AuditAllClashes()
    {
        return _clashDetector.AuditAllSchedules(_database.Schedules, _database.Venues);
    }

    public void SeedSampleData()
    {
        if (_database.Courses.Count > 0 || _database.Lecturers.Count > 0 || _database.Venues.Count > 0)
        {
            return;
        }

        AddCourse(new Course { CourseCode = "SEN201", CourseTitle = "Software Engineering", CreditUnits = 3, Cohort = "200L SEN" });
        AddCourse(new Course { CourseCode = "CSC202", CourseTitle = "Data Structures", CreditUnits = 3, Cohort = "200L SEN" });
        AddCourse(new Course { CourseCode = "MTH204", CourseTitle = "Linear Algebra", CreditUnits = 3, Cohort = "200L CSC" });

        AddLecturer(new Lecturer { LecturerId = "LEC01", FullName = "Dr. A. Balogun", Department = "Software Engineering" });
        AddLecturer(new Lecturer { LecturerId = "LEC02", FullName = "Prof. K. Muka", Department = "Mathematics" });

        AddVenue(new Venue { VenueId = "LT1", Name = "Lecture Theatre 1", Capacity = 120 });
        AddVenue(new Venue { VenueId = "LAB2", Name = "Computing Lab 2", Capacity = 60 });

        AddSchedule(new ScheduleEntry
        {
            CourseCode = "SEN201",
            LecturerId = "LEC01",
            VenueId = "LT1",
            Day = DayOfWeek.Monday,
            StartTime = new TimeSpan(9, 0, 0),
            EndTime = new TimeSpan(11, 0, 0),
            ExpectedStudents = 85
        });

        AddSchedule(new ScheduleEntry
        {
            CourseCode = "CSC202",
            LecturerId = "LEC01",
            VenueId = "LAB2",
            Day = DayOfWeek.Monday,
            StartTime = new TimeSpan(11, 0, 0),
            EndTime = new TimeSpan(13, 0, 0),
            ExpectedStudents = 50
        });
    }

    private ServiceResult ValidateScheduleInputs(ScheduleEntry entry, out Course? course, out Venue? venue)
    {
        course = _database.Courses.FirstOrDefault(c =>
            c.CourseCode.Equals(entry.CourseCode.Trim(), StringComparison.OrdinalIgnoreCase));
        venue = _database.Venues.FirstOrDefault(v =>
            v.VenueId.Equals(entry.VenueId.Trim(), StringComparison.OrdinalIgnoreCase));

        if (course == null)
        {
            return ServiceResult.Fail($"Course '{entry.CourseCode}' does not exist.");
        }

        bool lecturerExists = _database.Lecturers.Any(l =>
            l.LecturerId.Equals(entry.LecturerId.Trim(), StringComparison.OrdinalIgnoreCase));
        if (!lecturerExists)
        {
            return ServiceResult.Fail($"Lecturer '{entry.LecturerId}' does not exist.");
        }

        if (venue == null)
        {
            return ServiceResult.Fail($"Venue '{entry.VenueId}' does not exist.");
        }

        if (entry.Day == DayOfWeek.Sunday)
        {
            return ServiceResult.Fail("Classes cannot be scheduled on Sunday.");
        }

        if (entry.StartTime >= entry.EndTime)
        {
            return ServiceResult.Fail("Start time must be strictly earlier than end time.");
        }

        if (entry.StartTime < EarliestAllowedTime || entry.EndTime > LatestAllowedTime)
        {
            return ServiceResult.Fail("Classes must be scheduled between 07:00 and 21:00.");
        }

        if (entry.ExpectedStudents <= 0)
        {
            return ServiceResult.Fail("Expected number of students must be greater than zero.");
        }

        return ServiceResult.Ok("Valid");
    }

    private string GenerateNextScheduleId()
    {
        int maxNumber = 0;
        foreach (ScheduleEntry s in _database.Schedules)
        {
            if (s.ScheduleId.StartsWith("SCH", StringComparison.OrdinalIgnoreCase) &&
                int.TryParse(s.ScheduleId.Substring(3), out int num) &&
                num > maxNumber)
            {
                maxNumber = num;
            }
        }

        return $"SCH{(maxNumber + 1):D3}";
    }

    private static List<ScheduleEntry> SortSchedules(IEnumerable<ScheduleEntry> entries)
    {
        return entries
            .OrderBy(s => s.Day == DayOfWeek.Sunday ? 7 : (int)s.Day)
            .ThenBy(s => s.StartTime)
            .ToList();
    }
}