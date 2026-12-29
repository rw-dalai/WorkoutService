using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using WorkoutService.Domain.Models.Customers;
using WorkoutService.Domain.Models.Goals;
using WorkoutService.Domain.Models.Shared;
using WorkoutService.Domain.Models.Workouts;
using WorkoutService.Infrastructure;
using Xunit.Abstractions;

namespace WorkoutService.Test.Infrastructure;

// SUT_ShouldXXX_WhenXXX

// SUT = What will be tested
// Should = What is expected to happen
// When = Under which condition

// TESTING: jeder Test bekommt eine neue Instanz und damit eine frische, leere Datenbank
public class WorkoutContextTest : IDisposable
{
    private readonly ITestOutputHelper _output;
    private readonly WorkoutContext _db;

    public WorkoutContextTest(ITestOutputHelper output)
    {
        _output = output;

        var options = new DbContextOptionsBuilder<WorkoutContext>()
            .UseSqlite("DataSource=:memory:")
            .LogTo(output.WriteLine, LogLevel.Information) // SQL: steht in der Ausgabe des einzelnen Tests
            .EnableSensitiveDataLogging() // SQL: mit den echten Werten statt ?, nur im Test
            .Options;

        _db = new WorkoutContext(options);
        _db.Database.EnsureDeleted();
        // SQLITE: die Datenbank lebt, solange diese Verbindung offen ist, Dispose schließt sie
        _db.Database.OpenConnection();
        _db.Database.EnsureCreated();
    }

    public void Dispose()
    {
        _db.Dispose();
    }


    [Fact]
    public void CreateDatabaseTest()
    {
        // SQL: das ganze Schema, so legt EnsureCreated es an
        _output.WriteLine(_db.Database.GenerateCreateScript());

        Assert.True(_db.Database.CanConnect());
    }

    // Famous Save and Retrieve Test: prüft das Mapping Entity -> DB und DB -> Entity für den ganzen Graphen
    [Fact]
    public void Single_ShouldReturnWholeGraph_WhenGraphIsSaved()
    {
        // Given (setup): ein Customer mit Account, Workout samt Termin und Goal
        var customer = new Customer("Ana", new Email("ana@example.com"));
        var userAccount = new UserAccount(customer, Role.User);

        // RELATION: bidirektional, AddSchedule setzt beide Seiten
        var workout = new Workout(customer, "Push Ups", false);
        workout.AddSchedule(new DateOnly(2026, 12, 14), new TimeSlot(new TimeOnly(18, 0), new TimeOnly(19, 0)));

        var goal = new StreakGoal(customer, 7);

        // EF CORE: Add merkt alles vor, was von hier aus erreichbar ist, auch den Customer und den Termin
        _db.AddRange(userAccount, workout, goal);
        _db.SaveChanges(); // Entity -> DB
        _db.ChangeTracker.Clear(); // leert den Cache

        // When (SUT)
        var loadedWorkout = _db.Workouts.Include(w => w.Schedules).Single(w => w.Id == workout.Id); // DB -> Entity
        var loadedUserAccount = _db.UserAccounts.Single(a => a.Id == userAccount.Id);
        var loadedGoal = _db.Goals.Single(g => g.Id == goal.Id);

        // Then (assertions)
        Assert.Single(loadedWorkout.Schedules);
        Assert.Equal(Role.User, loadedUserAccount.Role);
        Assert.IsType<StreakGoal>(loadedGoal);
    }

    [Fact]
    public void SaveChanges_ShouldFail_WhenEmailAlreadyExists()
    {
        // Given (setup)
        _db.Customers.Add(new Customer("Ana", new Email("ana@example.com")));
        _db.SaveChanges();
        _db.Customers.Add(new Customer("Ana", new Email("ana@example.com")));

        // When, Then
        Assert.Throws<DbUpdateException>(() => _db.SaveChanges());
    }

    [Fact]
    public void SaveChanges_ShouldFail_WhenTitleExistsForSameCustomer()
    {
        // Given (setup)
        var customer = new Customer("Ana", new Email("ana@example.com"));
        _db.Customers.Add(customer);
        _db.Workouts.Add(new Workout(customer, "Push Ups", false));
        _db.SaveChanges();
        _db.Workouts.Add(new Workout(customer, "Push Ups", false));

        // When, Then
        Assert.Throws<DbUpdateException>(() => _db.SaveChanges());
    }

    [Fact]
    public void SaveChanges_ShouldSucceed_WhenSameTitleForOtherCustomer()
    {
        // Given (setup)
        var ana = new Customer("Ana", new Email("ana@example.com"));
        var berta = new Customer("Berta", new Email("berta@example.com"));
        _db.Customers.AddRange(ana, berta);
        _db.Workouts.Add(new Workout(ana, "Push Ups", false));
        _db.SaveChanges();

        // When (SUT)
        var saved = new Workout(berta, "Push Ups", false);
        _db.Workouts.Add(saved);
        _db.SaveChanges();

        // Then (assertions)
        Assert.NotEqual(0, saved.Id);
    }

}
