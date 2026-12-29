namespace WorkoutService.Domain.Models.Workouts;

// EF CORE: Value Object, end allein wäre in SQL reserviert
public record TimeSlot
{
    public TimeOnly StartTime { get; private set; }

    // INVARIANT: nach StartTime
    public TimeOnly EndTime { get; private set; }

    public TimeSlot(TimeOnly startTime, TimeOnly endTime)
    {
        ArgumentOutOfRangeException.ThrowIfGreaterThanOrEqual(startTime, endTime);

        StartTime = startTime;
        EndTime = endTime;
    }

    public TimeSpan Duration => EndTime - StartTime;

    // RULE: nur berühren ist keine Überlappung
    public bool Overlaps(TimeSlot other)
    {
        return StartTime < other.EndTime && other.StartTime < EndTime;
    }
}
