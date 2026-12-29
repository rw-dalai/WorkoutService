using WorkoutService.Domain.Models.Customers;

namespace WorkoutService.Domain.Models.Goals;

public class StreakGoal : Goal
{
    // INVARIANT: positiv. EF CORE: die Spalte bleibt nullable (eine Tabelle)
    public int TargetDays { get; private set; }

    // EF CORE: baut das Objekt beim Lesen und füllt danach die Properties
    protected StreakGoal() { }

    public StreakGoal(Customer customer, int targetDays) : base(customer)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(targetDays);

        TargetDays = targetDays;
    }
}
