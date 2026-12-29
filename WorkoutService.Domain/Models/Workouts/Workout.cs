using WorkoutService.Domain.Exceptions;
using WorkoutService.Domain.Models.Customers;
using WorkoutService.Domain.Models.Shared;

namespace WorkoutService.Domain.Models.Workouts;

public class Workout : BaseEntity
{
    // --- Constants ---
    
    public const int MinTitleLength = 3;
    public const int MaxTitleLength = 100;
    
    
    // --- Properties ---
    
    // RELATION: 1:n uni, Aggregation, das Workout kennt seinen Customer, FK CustomerId, not null
    public long CustomerId { get; private set; }
    public Customer Customer { get; private set; }

    // INVARIANT: MinTitleLength bis MaxTitleLength Zeichen
    public string Title { get; private set; }

    // TODO: Done wandert zum Termin, das Frontend liest es noch am Workout
    public bool Done { get; private set; }

    public Priority Priority { get; private set; }

    // RELATION: 1:n bi, Komposition, Workout und Schedule kennen einander, der FK WorkoutId liegt in Schedule
    private readonly List<Schedule> _schedules = [];
    public IReadOnlyList<Schedule> Schedules => _schedules.AsReadOnly();

    
    // --- EF Core Constructor ---
#pragma warning disable CS8618
    // EF CORE: baut das Objekt beim Lesen und füllt danach die Properties
    protected Workout() { }
#pragma warning restore CS8618

    
    // --- Business Constructor ---
    
    public Workout(Customer customer, string title, bool done)
    {
        ArgumentNullException.ThrowIfNull(customer);

        Customer = customer;
        CustomerId = customer.Id;
        Title = CheckedTitle(title);
        Done = done;
        Priority = Priority.Medium;
    }

    
    // --- Business Methods ---
    
    public void Rename(string title)
    {
        Title = CheckedTitle(title);
    }

    public void MarkDone(bool done)
    {
        Done = done;
    }

    public void ChangePriority(Priority priority)
    {
        Priority = priority;
    }
    
    // RELATION: bidirektional, diese Methode pflegt beide Seiten
    public Schedule AddSchedule(DateOnly date, TimeSlot timeSlot)
    {
        var schedule = new Schedule(this, date, timeSlot);

        // RULE: keine überlappenden Termine am selben Tag
        var overlaps = _schedules.Any(existing => existing.Date == date && existing.TimeSlot.Overlaps(timeSlot));
        Rules.Require(!overlaps, "Schedule overlaps with an existing schedule");

        _schedules.Add(schedule);
        return schedule;
    }

    
    // --- Private Helpers ---
    
    private static string CheckedTitle(string title)
    {
        var trimmedTitle = title.Trim();

        ArgumentOutOfRangeException.ThrowIfLessThan(trimmedTitle.Length, MinTitleLength);
        ArgumentOutOfRangeException.ThrowIfGreaterThan(trimmedTitle.Length, MaxTitleLength);

        return trimmedTitle;
    }
}
