using Microsoft.EntityFrameworkCore;
using WorkoutService.Domain.Models.Customers;
using WorkoutService.Domain.Models.Goals;
using WorkoutService.Domain.Models.Shared;
using WorkoutService.Domain.Models.Workouts;

namespace WorkoutService.Infrastructure;

public class WorkoutContext(DbContextOptions<WorkoutContext> options) : DbContext(options)
{
    // --- DbSets: je DbSet eine Tabelle in der Datenbank ---

    public DbSet<Customer> Customers => Set<Customer>();
    public DbSet<UserAccount> UserAccounts => Set<UserAccount>();
    public DbSet<Workout> Workouts => Set<Workout>();
    public DbSet<Goal> Goals => Set<Goal>();


    // --- OnModelCreating: konfiguriert das ORM und damit die Datenbank ---

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Customer>(customer =>
        {
            // RICH TYPE
            customer.Property(c => c.Email).HasConversion(e => e.Value, v => new Email(v));

            // INDEX
            customer.HasIndex(c => c.Email).IsUnique().HasDatabaseName("uk_customer_email");
        });

        modelBuilder.Entity<UserAccount>(userAccount =>
        {
            // RELATION: 1:1 uni, Aggregation
            userAccount
                .HasOne(a => a.Customer)
                .WithOne()
                // bei 1:1 nötig: sagt, welche Seite den FK trägt
                .HasForeignKey<UserAccount>("CustomerId")
                .OnDelete(DeleteBehavior.Restrict);

            // ENUM
            userAccount.Property(a => a.Role).HasConversion<string>();
        });

        modelBuilder.Entity<Workout>(workout =>
        {
            // RELATION: 1:n uni, Aggregation
            workout
                .HasOne(w => w.Customer)
                .WithMany()
                .OnDelete(DeleteBehavior.Restrict);

            // RELATION: 1:n bi, Komposition
            workout
                .HasMany(w => w.Schedules)
                .WithOne(s => s.Workout)
                .OnDelete(DeleteBehavior.Cascade);

            // LENGTH
            workout.Property(w => w.Title).HasMaxLength(Workout.MaxTitleLength);

            // ENUM
            workout.Property(w => w.Priority).HasConversion<string>();

            // INDEX
            workout.HasIndex(w => new { w.CustomerId, w.Title })
                .IsUnique()
                .HasDatabaseName("uk_workout_customer_title");
        });

        modelBuilder.Entity<Schedule>(schedule =>
        {
            // VALUE OBJECT
            schedule.OwnsOne(s => s.TimeSlot);
        });

        modelBuilder.Entity<Goal>(goal =>
        {
            // RELATION: 1:n uni, Aggregation
            goal.HasOne(g => g.Customer)
                .WithMany()
                .OnDelete(DeleteBehavior.Restrict);

            // INHERITANCE
            goal.HasDiscriminator(g => g.Type)
                .HasValue<StreakGoal>("STREAK")
                .HasValue<DurationGoal>("DURATION");
        });
    }
}
