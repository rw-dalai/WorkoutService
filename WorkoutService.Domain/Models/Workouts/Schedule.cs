using WorkoutService.Domain.Models.Shared;

namespace WorkoutService.Domain.Models.Workouts;

public class Schedule : BaseEntity
{
    // --- Properties ---
    
    // RELATION: 1:n bi, Komposition, Workout und Schedule kennen einander, FK WorkoutId, not null
    public Workout Workout { get; private set; }

    public DateOnly Date { get; private set; }

    // EF CORE: Value Object, zwei Spalten in dieser Tabelle
    public TimeSlot TimeSlot { get; private set; }


    // --- EF Core Constructor ---

    // EF CORE: baut das Objekt beim Lesen und füllt danach die Properties
#pragma warning disable CS8618
    protected Schedule() { }
#pragma warning restore CS8618


    // --- Business Constructor ---
    
    // COMPOSITION: nur das Workout legt einen Termin an
    internal Schedule(Workout workout, DateOnly date, TimeSlot timeSlot)
    {
        ArgumentNullException.ThrowIfNull(workout);
        ArgumentNullException.ThrowIfNull(timeSlot);

        Workout = workout;
        Date = date;
        TimeSlot = timeSlot;
    }
}
