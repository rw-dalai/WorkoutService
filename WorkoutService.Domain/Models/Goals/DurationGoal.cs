using WorkoutService.Domain.Models.Customers;

namespace WorkoutService.Domain.Models.Goals;

public class DurationGoal : Goal
{
    // INVARIANT: positiv. EF CORE: die Spalte bleibt nullable (eine Tabelle)
    public int TargetMinutesPerWeek { get; private set; }

    // EF CORE: baut das Objekt beim Lesen und füllt danach die Properties
    protected DurationGoal() { }

    public DurationGoal(Customer customer, int targetMinutesPerWeek) : base(customer)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(targetMinutesPerWeek);

        TargetMinutesPerWeek = targetMinutesPerWeek;
    }
}
