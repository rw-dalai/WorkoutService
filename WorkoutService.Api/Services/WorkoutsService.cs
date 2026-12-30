using Microsoft.EntityFrameworkCore;
using WorkoutService.Api.Dtos;
using WorkoutService.Api.Exceptions;
using WorkoutService.Domain.Exceptions;
using WorkoutService.Domain.Models.Workouts;
using WorkoutService.Infrastructure;

namespace WorkoutService.Api.Services;

// SERVICE: ein Use Case je Methode, gibt immer ein Response DTO zurück, nie die Entity
// TRANSACTION: alle Änderungen eines SaveChangesAsync werden gemeinsam gespeichert oder zurückgerollt
public class WorkoutsService(WorkoutContext db, ILogger<WorkoutsService> logger)
{
    public async Task<List<WorkoutResponse>> GetWorkouts(CancellationToken cancellationToken)
    {
        logger.LogDebug("Get workouts");

        // LOGIN: später nur die Workouts des eingeloggten Customers

        // EF CORE: Select wird Teil des SQL, die Datenbank liefert nur die drei Spalten der Response
        // SQL: SELECT Id, Title, Done FROM Workouts
        var response = await db.Workouts
            .Select(w => new WorkoutResponse(w.Id, w.Title, w.Done))
            .ToListAsync(cancellationToken);

        logger.LogInformation("Found {Count} workouts", response.Count);
        return response;
    }

    public async Task<WorkoutResponse> GetWorkout(long workoutId, CancellationToken cancellationToken)
    {
        logger.LogDebug("Get workout {WorkoutId}", workoutId);

        // LOGIN: Darfst du das? Kommt mit dem Login, dann zusätzlich der Customer im Where !

        // SQL: SELECT Id, Title, Done FROM Workouts WHERE Id = @id LIMIT 1
        var response = await db.Workouts
            .Where(w => w.Id == workoutId)
            .Select(w => new WorkoutResponse(w.Id, w.Title, w.Done))
            .FirstOrDefaultAsync(cancellationToken)
            ?? throw NotFoundException.Of("Workout", workoutId);

        logger.LogInformation("Found workout {WorkoutId}", workoutId);
        return response;
    }

    public async Task<WorkoutResponse> AddWorkout(long customerId, CreateWorkoutRequest request, CancellationToken cancellationToken)
    {
        logger.LogDebug("Add workout {Title}", request.Title);

        // FETCH: Gibt's das?
        // SQL: SELECT * FROM Customers WHERE Id = @customerId LIMIT 1
        var customer = await db.Customers.FindAsync([customerId], cancellationToken)
            ?? throw NotFoundException.Of("Customer", customerId);

        await EnsureTitleAvailable(customer.Id, request.Title, cancellationToken);

        // SQL: INSERT INTO Workouts (CustomerId, Title, Done, Priority) VALUES (...)
        var workout = new Workout(customer, request.Title, false);
        db.Workouts.Add(workout);
        await db.SaveChangesAsync(cancellationToken);

        // MAP: Entity to Response
        var response = new WorkoutResponse(workout.Id, workout.Title, workout.Done);
        logger.LogInformation("Added workout {WorkoutId}", workout.Id);
        return response;
    }

    public async Task<WorkoutResponse> UpdateWorkout(long workoutId, UpdateWorkoutRequest request, CancellationToken cancellationToken)
    {
        logger.LogDebug("Update workout {WorkoutId}", workoutId);

        // FETCH: Gibt's das?
        // EF CORE: FindAsync prüft zuerst den Change Tracker
        // SQL: SELECT * FROM Workouts WHERE Id = @id LIMIT 1
        var workout = await db.Workouts.FindAsync([workoutId], cancellationToken)
            ?? throw NotFoundException.Of("Workout", workoutId);

        // LOGIN: Darfst du das? Kommt mit dem Login, sonst ForbiddenException

        // RULE: nur ein neuer Titel kann schon anderweitig vergeben sein
        if (workout.Title != request.Title)
            await EnsureTitleAvailable(workout.CustomerId, request.Title, cancellationToken);

        // SQL: UPDATE Workouts SET Title = @title, Done = @done WHERE Id = @id
        workout.Rename(request.Title);
        workout.MarkDone(request.Done);
        await db.SaveChangesAsync(cancellationToken);

        // MAP: Entity to Response
        var response = new WorkoutResponse(workout.Id, workout.Title, workout.Done);
        logger.LogInformation("Updated workout {WorkoutId}", workoutId);
        return response;
    }

    public async Task DeleteWorkout(long workoutId, CancellationToken cancellationToken)
    {
        logger.LogDebug("Delete workout {WorkoutId}", workoutId);

        // FETCH: Gibt's das?
        // EF CORE: FindAsync prüft zuerst den Change Tracker
        // SQL: SELECT * FROM Workouts WHERE Id = @id LIMIT 1
        var workout = await db.Workouts.FindAsync([workoutId], cancellationToken)
            ?? throw NotFoundException.Of("Workout", workoutId);

        // LOGIN: Darfst du das? Kommt mit dem Login, sonst ForbiddenException !

        // EF CORE: die Termine löscht die Datenbank mit (ON DELETE CASCADE)
        // SQL: DELETE FROM Workouts WHERE Id = @id
        db.Workouts.Remove(workout);
        await db.SaveChangesAsync(cancellationToken);

        logger.LogInformation("Deleted workout {WorkoutId}", workoutId);
    }

    public async Task DeleteWorkouts(CancellationToken cancellationToken)
    {
        logger.LogDebug("Delete workouts");

        // LOGIN: später nur die Workouts des eingeloggten Customers

        // EF CORE: ein einziges DELETE ohne SaveChanges, die Termine löscht die Datenbank mit (ON DELETE CASCADE)
        // SQL: DELETE FROM Workouts
        await db.Workouts.ExecuteDeleteAsync(cancellationToken);

        logger.LogInformation("Deleted workouts");
    }

    // --- Business Rules ---

    private async Task EnsureTitleAvailable(long customerId, string title, CancellationToken cancellationToken)
    {
        // RULE: ein Titel nur einmal je Customer
        // SQL: SELECT EXISTS (SELECT 1 FROM Workouts WHERE CustomerId = @customerId AND Title = @title)
        if (await db.Workouts.AnyAsync(w => w.CustomerId == customerId && w.Title == title, cancellationToken))
            throw new BusinessException("A workout with this title already exists");
    }
}
