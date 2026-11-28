using ClassTimetableSystem.Data;
using ClassTimetableSystem.Models;
using ClassTimetableSystem.Services;
using Xunit;

namespace ClassTimetableSystem.Tests;

public class InMemoryRepository : IDataRepository
{
    private TimetableDatabase _db = new();

    public TimetableDatabase Load() => _db;

    public void Save(TimetableDatabase database)
    {
        _db = database;
    }
}

public class TimetableServiceTests
{
    private TimetableService CreateSeededService()
    {
        TimetableService service = new(new InMemoryRepository(), new ClashDetector());
        service.AddCourse(new Course { CourseCode = "SEN201", CourseTitle = "Software Engineering", CreditUnits = 3, Cohort = "200L SEN" });
        service.AddCourse(new Course { CourseCode = "CSC202", CourseTitle = "Data Structures", CreditUnits = 3, Cohort = "200L CSC" });
        service.AddCourse(new Course { CourseCode = "SEN202", CourseTitle = "Algorithms", CreditUnits = 3, Cohort = "200L SEN" });
        service.AddLecturer(new Lecturer { LecturerId = "LEC01", FullName = "Dr. A. Balogun", Department = "Software Engineering" });
        service.AddLecturer(new Lecturer { LecturerId = "LEC02", FullName = "Dr. B. Okafor", Department = "Computer Science" });
        service.AddVenue(new Venue { VenueId = "LT1", Name = "Lecture Theatre 1", Capacity = 100 });
        service.AddVenue(new Venue { VenueId = "LT2", Name = "Lecture Theatre 2", Capacity = 80 });
        return service;
    }

    [Fact]
    public void AddSchedule_ValidEntry_Succeeds()
    {
        TimetableService service = CreateSeededService();

        ServiceResult result = service.AddSchedule(new ScheduleEntry
        {
            CourseCode = "SEN201",
            LecturerId = "LEC01",
            VenueId = "LT1",
            Day = DayOfWeek.Monday,
            StartTime = new TimeSpan(9, 0, 0),
            EndTime = new TimeSpan(11, 0, 0),
            ExpectedStudents = 80
        });

        Assert.True(result.Success);
        Assert.Single(service.GetAllSchedules());
    }

    [Fact]
    public void AddSchedule_BackToBackSlot_DoesNotClash()
    {
        TimetableService service = CreateSeededService();

        service.AddSchedule(new ScheduleEntry
        {
            CourseCode = "SEN201",
            LecturerId = "LEC01",
            VenueId = "LT1",
            Day = DayOfWeek.Monday,
            StartTime = new TimeSpan(9, 0, 0),
            EndTime = new TimeSpan(11, 0, 0),
            ExpectedStudents = 80
        });

        ServiceResult second = service.AddSchedule(new ScheduleEntry
        {
            CourseCode = "CSC202",
            LecturerId = "LEC01",
            VenueId = "LT1",
            Day = DayOfWeek.Monday,
            StartTime = new TimeSpan(11, 0, 0),
            EndTime = new TimeSpan(13, 0, 0),
            ExpectedStudents = 60
        });

        Assert.True(second.Success);
        Assert.Empty(second.Clashes);
    }

    [Fact]
    public void AddSchedule_VenueClash_FailsWithVenueClash()
    {
        TimetableService service = CreateSeededService();

        service.AddSchedule(new ScheduleEntry
        {
            CourseCode = "SEN201",
            LecturerId = "LEC01",
            VenueId = "LT1",
            Day = DayOfWeek.Monday,
            StartTime = new TimeSpan(9, 0, 0),
            EndTime = new TimeSpan(11, 0, 0),
            ExpectedStudents = 80
        });

        ServiceResult clash = service.AddSchedule(new ScheduleEntry
        {
            CourseCode = "CSC202",
            LecturerId = "LEC02",
            VenueId = "LT1",
            Day = DayOfWeek.Monday,
            StartTime = new TimeSpan(10, 0, 0),
            EndTime = new TimeSpan(12, 0, 0),
            ExpectedStudents = 50
        });

        Assert.False(clash.Success);
        Assert.Contains(clash.Clashes, c => c.Type == ClashType.VenueClash);
    }

    [Fact]
    public void AddSchedule_LecturerClash_FailsWithLecturerClash()
    {
        TimetableService service = CreateSeededService();

        service.AddSchedule(new ScheduleEntry
        {
            CourseCode = "SEN201",
            LecturerId = "LEC01",
            VenueId = "LT1",
            Day = DayOfWeek.Tuesday,
            StartTime = new TimeSpan(10, 0, 0),
            EndTime = new TimeSpan(12, 0, 0),
            ExpectedStudents = 80
        });

        ServiceResult clash = service.AddSchedule(new ScheduleEntry
        {
            CourseCode = "CSC202",
            LecturerId = "LEC01",
            VenueId = "LT2",
            Day = DayOfWeek.Tuesday,
            StartTime = new TimeSpan(11, 0, 0),
            EndTime = new TimeSpan(13, 0, 0),
            ExpectedStudents = 50
        });

        Assert.False(clash.Success);
        Assert.Contains(clash.Clashes, c => c.Type == ClashType.LecturerClash);
    }

    [Fact]
    public void AddSchedule_CohortClash_FailsWithCohortClash()
    {
        TimetableService service = CreateSeededService();

        service.AddSchedule(new ScheduleEntry
        {
            CourseCode = "SEN201",
            LecturerId = "LEC01",
            VenueId = "LT1",
            Day = DayOfWeek.Wednesday,
            StartTime = new TimeSpan(8, 0, 0),
            EndTime = new TimeSpan(10, 0, 0),
            ExpectedStudents = 70
        });

        ServiceResult clash = service.AddSchedule(new ScheduleEntry
        {
            CourseCode = "SEN202",
            LecturerId = "LEC02",
            VenueId = "LT2",
            Day = DayOfWeek.Wednesday,
            StartTime = new TimeSpan(9, 0, 0),
            EndTime = new TimeSpan(11, 0, 0),
            ExpectedStudents = 70
        });

        Assert.False(clash.Success);
        Assert.Contains(clash.Clashes, c => c.Type == ClashType.CohortClash);
    }

    [Fact]
    public void AddSchedule_CapacityExceeded_FailsWithCapacityError()
    {
        TimetableService service = CreateSeededService();

        ServiceResult result = service.AddSchedule(new ScheduleEntry
        {
            CourseCode = "SEN201",
            LecturerId = "LEC01",
            VenueId = "LT1",
            Day = DayOfWeek.Thursday,
            StartTime = new TimeSpan(9, 0, 0),
            EndTime = new TimeSpan(11, 0, 0),
            ExpectedStudents = 150
        });

        Assert.False(result.Success);
        Assert.Contains(result.Clashes, c => c.Type == ClashType.CapacityExceeded);
    }

    [Fact]
    public void DeleteVenue_InUseBySchedule_FailsReferentialIntegrity()
    {
        TimetableService service = CreateSeededService();

        service.AddSchedule(new ScheduleEntry
        {
            CourseCode = "SEN201",
            LecturerId = "LEC01",
            VenueId = "LT1",
            Day = DayOfWeek.Friday,
            StartTime = new TimeSpan(9, 0, 0),
            EndTime = new TimeSpan(11, 0, 0),
            ExpectedStudents = 50
        });

        ServiceResult deleteResult = service.DeleteVenue("LT1");

        Assert.False(deleteResult.Success);
    }

    [Fact]
    public void UpdateSchedule_ShiftingOwnTime_DoesNotSelfClash()
    {
        TimetableService service = CreateSeededService();

        service.AddSchedule(new ScheduleEntry
        {
            CourseCode = "SEN201",
            LecturerId = "LEC01",
            VenueId = "LT1",
            Day = DayOfWeek.Monday,
            StartTime = new TimeSpan(9, 0, 0),
            EndTime = new TimeSpan(11, 0, 0),
            ExpectedStudents = 80
        });

        string id = service.GetAllSchedules()[0].ScheduleId;

        ServiceResult updateResult = service.UpdateSchedule(new ScheduleEntry
        {
            ScheduleId = id,
            CourseCode = "SEN201",
            LecturerId = "LEC01",
            VenueId = "LT1",
            Day = DayOfWeek.Monday,
            StartTime = new TimeSpan(9, 30, 0),
            EndTime = new TimeSpan(11, 30, 0),
            ExpectedStudents = 80
        });

        Assert.True(updateResult.Success);
    }

    [Fact]
    public void JsonDataRepository_SavesAndReloadsSchedules()
    {
        string tempFile = Path.Combine(Path.GetTempPath(), $"ctms_test_{Guid.NewGuid()}.json");
        try
        {
            JsonDataRepository repo = new(tempFile);
            TimetableService writer = new(repo, new ClashDetector());
            writer.AddCourse(new Course { CourseCode = "SEN201", CourseTitle = "Software Engineering", CreditUnits = 3, Cohort = "200L SEN" });
            writer.AddLecturer(new Lecturer { LecturerId = "LEC01", FullName = "Dr. A. Balogun", Department = "Software Engineering" });
            writer.AddVenue(new Venue { VenueId = "LT1", Name = "Lecture Theatre 1", Capacity = 100 });
            writer.AddSchedule(new ScheduleEntry
            {
                CourseCode = "SEN201",
                LecturerId = "LEC01",
                VenueId = "LT1",
                Day = DayOfWeek.Monday,
                StartTime = new TimeSpan(9, 0, 0),
                EndTime = new TimeSpan(11, 0, 0),
                ExpectedStudents = 60
            });

            TimetableService reader = new(new JsonDataRepository(tempFile), new ClashDetector());
            Assert.Single(reader.GetAllSchedules());
            Assert.Equal("SEN201", reader.GetAllSchedules()[0].CourseCode);
        }
        finally
        {
            if (File.Exists(tempFile))
            {
                File.Delete(tempFile);
            }
        }
    }
}