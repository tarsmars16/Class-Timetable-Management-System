using ClassTimetableSystem.Models;

namespace ClassTimetableSystem.Services;

public class ClashDetector
{
    public bool TimesOverlap(
        DayOfWeek dayA, TimeSpan startA, TimeSpan endA,
        DayOfWeek dayB, TimeSpan startB, TimeSpan endB)
    {
        if (dayA != dayB)
        {
            return false;
        }

        return startA < endB && startB < endA;
    }

    public List<ClashDetail> DetectClashes(
        ScheduleEntry candidate,
        List<ScheduleEntry> existingSchedules,
        Venue? assignedVenue)
    {
        List<ClashDetail> clashes = new();

        if (assignedVenue != null && candidate.ExpectedStudents > assignedVenue.Capacity)
        {
            clashes.Add(new ClashDetail
            {
                Type = ClashType.CapacityExceeded,
                ConflictingScheduleId = candidate.ScheduleId,
                Message = $"Venue '{assignedVenue.Name}' ({assignedVenue.VenueId}) capacity is {assignedVenue.Capacity}, but {candidate.ExpectedStudents} students are expected."
            });
        }

        foreach (ScheduleEntry existing in existingSchedules)
        {
            if (!string.IsNullOrEmpty(candidate.ScheduleId) &&
                existing.ScheduleId.Equals(candidate.ScheduleId, StringComparison.OrdinalIgnoreCase))
            {
                continue;
            }

            if (!TimesOverlap(
                candidate.Day, candidate.StartTime, candidate.EndTime,
                existing.Day, existing.StartTime, existing.EndTime))
            {
                continue;
            }

            string slot = $"{existing.Day} {existing.StartTime:hh\\:mm}-{existing.EndTime:hh\\:mm}";

            if (existing.VenueId.Equals(candidate.VenueId, StringComparison.OrdinalIgnoreCase))
            {
                clashes.Add(new ClashDetail
                {
                    Type = ClashType.VenueClash,
                    ConflictingScheduleId = existing.ScheduleId,
                    Message = $"Venue '{candidate.VenueId}' is already booked by {existing.CourseCode} ({existing.ScheduleId}) on {slot}."
                });
            }

            if (existing.LecturerId.Equals(candidate.LecturerId, StringComparison.OrdinalIgnoreCase))
            {
                clashes.Add(new ClashDetail
                {
                    Type = ClashType.LecturerClash,
                    ConflictingScheduleId = existing.ScheduleId,
                    Message = $"Lecturer '{candidate.LecturerId}' is already teaching {existing.CourseCode} ({existing.ScheduleId}) on {slot}."
                });
            }

            if (existing.Cohort.Equals(candidate.Cohort, StringComparison.OrdinalIgnoreCase))
            {
                clashes.Add(new ClashDetail
                {
                    Type = ClashType.CohortClash,
                    ConflictingScheduleId = existing.ScheduleId,
                    Message = $"Cohort '{candidate.Cohort}' already has {existing.CourseCode} ({existing.ScheduleId}) scheduled on {slot}."
                });
            }
        }

        return clashes;
    }

    public List<ClashDetail> AuditAllSchedules(List<ScheduleEntry> schedules, List<Venue> venues)
    {
        List<ClashDetail> allClashes = new();

        for (int i = 0; i < schedules.Count; i++)
        {
            ScheduleEntry current = schedules[i];
            Venue? venue = venues.FirstOrDefault(v =>
                v.VenueId.Equals(current.VenueId, StringComparison.OrdinalIgnoreCase));

            if (venue != null && current.ExpectedStudents > venue.Capacity)
            {
                allClashes.Add(new ClashDetail
                {
                    Type = ClashType.CapacityExceeded,
                    ConflictingScheduleId = current.ScheduleId,
                    Message = $"Schedule {current.ScheduleId} ({current.CourseCode}) exceeds capacity of venue '{venue.VenueId}' ({current.ExpectedStudents}/{venue.Capacity})."
                });
            }

            for (int j = i + 1; j < schedules.Count; j++)
            {
                ScheduleEntry other = schedules[j];

                if (!TimesOverlap(
                    current.Day, current.StartTime, current.EndTime,
                    other.Day, other.StartTime, other.EndTime))
                {
                    continue;
                }

                string slot = $"{current.Day} {current.StartTime:hh\\:mm}-{current.EndTime:hh\\:mm}";

                if (current.VenueId.Equals(other.VenueId, StringComparison.OrdinalIgnoreCase))
                {
                    allClashes.Add(new ClashDetail
                    {
                        Type = ClashType.VenueClash,
                        ConflictingScheduleId = $"{current.ScheduleId} & {other.ScheduleId}",
                        Message = $"Venue '{current.VenueId}' double-booked by {current.ScheduleId} and {other.ScheduleId} on {slot}."
                    });
                }

                if (current.LecturerId.Equals(other.LecturerId, StringComparison.OrdinalIgnoreCase))
                {
                    allClashes.Add(new ClashDetail
                    {
                        Type = ClashType.LecturerClash,
                        ConflictingScheduleId = $"{current.ScheduleId} & {other.ScheduleId}",
                        Message = $"Lecturer '{current.LecturerId}' double-booked by {current.ScheduleId} and {other.ScheduleId} on {slot}."
                    });
                }

                if (current.Cohort.Equals(other.Cohort, StringComparison.OrdinalIgnoreCase))
                {
                    allClashes.Add(new ClashDetail
                    {
                        Type = ClashType.CohortClash,
                        ConflictingScheduleId = $"{current.ScheduleId} & {other.ScheduleId}",
                        Message = $"Cohort '{current.Cohort}' double-booked by {current.ScheduleId} and {other.ScheduleId} on {slot}."
                    });
                }
            }
        }

        return allClashes;
    }
}