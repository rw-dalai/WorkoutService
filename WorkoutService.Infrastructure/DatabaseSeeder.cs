using System.Globalization;
using WorkoutService.Domain.Models.Customers;
using WorkoutService.Domain.Models.Goals;
using WorkoutService.Domain.Models.Shared;
using WorkoutService.Domain.Models.Workouts;

namespace WorkoutService.Infrastructure;

// DEVELOPMENT ENVIRONMENT: füllt die leere Datenbank über die Domäne, mit ihren Regeln
public class DatabaseSeeder(WorkoutContext db, TimeProvider timeProvider)
{
    public void Seed()
    {
        if (db.Customers.Any())
        {
            return; // schon gefüllt
        }

        var ana = SeedCustomers();
        SeedWorkouts(ana);
        SeedGoals(ana);
    }

    // SEED: gibt Ana zurück, ihr gehören alle Workouts und Goals
    private Customer SeedCustomers()
    {
        var ana = new Customer("Ana", new Email("ana@example.com"));
        var sam = new Customer("Sam Admin", new Email("sam@example.com"));
        db.Customers.AddRange(ana, sam);

        db.UserAccounts.AddRange(
            new UserAccount(ana, Role.User),
            new UserAccount(sam, Role.Admin));

        db.SaveChanges();
        return ana;
    }

    // SEED: genau diese zwei Workouts, das Frontend erwartet sie
    private void SeedWorkouts(Customer ana)
    {
        // TIME PROVIDER: Termine relativ zu heute, so veraltet der Seed nicht
        var today = DateOnly.FromDateTime(timeProvider.GetLocalNow().DateTime);

        var pushUps = new Workout(ana, "Push Ups", false);
        pushUps.ChangePriority(Priority.High);
        pushUps.AddSchedule(today, Slot("07:00", "07:30"));
        pushUps.AddSchedule(today.AddDays(1), Slot("07:00", "07:30"));

        var sleeping = new Workout(ana, "Sleeping", true);
        sleeping.AddSchedule(today.AddDays(-1), Slot("22:00", "23:00"));
        sleeping.AddSchedule(today, Slot("22:00", "23:00"));

        // EF CORE: die Termine werden mit ihrem Workout gespeichert
        db.Workouts.AddRange(pushUps, sleeping);
        db.SaveChanges();
    }

    private void SeedGoals(Customer ana)
    {
        db.Goals.AddRange(new StreakGoal(ana, 7), new DurationGoal(ana, 150));
        db.SaveChanges();
    }

    private static TimeSlot Slot(string start, string end)
    {
        return new TimeSlot(
            TimeOnly.Parse(start, CultureInfo.InvariantCulture),
            TimeOnly.Parse(end, CultureInfo.InvariantCulture));
    }
}
