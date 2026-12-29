using WorkoutService.Domain.Exceptions;
using WorkoutService.Domain.Models.Customers;
using WorkoutService.Domain.Models.Shared;
using WorkoutService.Domain.Models.Workouts;

namespace WorkoutService.Test.Domain.Models.Workouts;

// SUT_ShouldXXX_WhenXXX

// SUT = What will be tested
// Should = What is expected to happen
// When = Under which condition

public class WorkoutTest
{
    [Fact]
    public void AddSchedule_ShouldThrowBusinessException_WhenSchedulesOverlap()
    {
        // Given (setup)
        var customer = new Customer("Ana", new Email("ana@example.com"));
        var workout = new Workout(customer, "Push Ups", false);
        var date = new DateOnly(2026, 12, 14);
        workout.AddSchedule(date, new TimeSlot(new TimeOnly(18, 0), new TimeOnly(19, 0)));

        // When, Then
        Assert.Throws<BusinessException>(
            () => workout.AddSchedule(date, new TimeSlot(new TimeOnly(18, 30), new TimeOnly(19, 30))));
    }

    [Fact]
    public void AddSchedule_ShouldAddSchedule_WhenSchedulesTouch()
    {
        // Given (setup)
        var customer = new Customer("Ana", new Email("ana@example.com"));
        var workout = new Workout(customer, "Push Ups", false);
        var date = new DateOnly(2026, 12, 14);
        workout.AddSchedule(date, new TimeSlot(new TimeOnly(18, 0), new TimeOnly(19, 0)));

        // When (SUT)
        workout.AddSchedule(date, new TimeSlot(new TimeOnly(19, 0), new TimeOnly(20, 0)));
        workout.AddSchedule(date, new TimeSlot(new TimeOnly(17, 0), new TimeOnly(18, 0)));

        // Then (assertions)
        Assert.Equal(3, workout.Schedules.Count);
    }
}
