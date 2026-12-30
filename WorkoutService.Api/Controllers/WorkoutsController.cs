using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WorkoutService.Api.Dtos;
using WorkoutService.Domain.Exceptions;
using WorkoutService.Domain.Models.Workouts;
using WorkoutService.Infrastructure;

namespace WorkoutService.Api.Controllers;

// SERVICE: noch keiner, der Controller spricht direkt mit dem DbContext
// ERROR: noch kein GlobalExceptionHandler, jede Methode fängt ihre Fehler selbst mit try/catch
[ApiController]
[Route("api/workouts")]
public class WorkoutsController(WorkoutContext db) : ControllerBase
{
    // GET /api/workouts
    // 200 OK -> List<WorkoutResponse>
    [HttpGet]
    public async Task<ActionResult<List<WorkoutResponse>>> GetAllWorkouts(
        CancellationToken cancellationToken)
    {
        // fetch
        var response = await db.Workouts
            .Select(w => new WorkoutResponse(w.Id, w.Title, w.Done))
            .ToListAsync(cancellationToken);

        return Ok(response); // map to 200
    }

    // GET /api/workouts/{id}
    // 200 OK -> WorkoutResponse
    // 404 NOT FOUND -> ProblemDetails
    [HttpGet("{id}")]
    public async Task<ActionResult<WorkoutResponse>> GetOneWorkout(
        long id, CancellationToken cancellationToken)
    {
        // fetch
        var workout = await db.Workouts.FirstOrDefaultAsync(w => w.Id == id, cancellationToken);
        if (workout is null)
        {
            return Problem(
                detail: $"Workout {id} not found", 
                statusCode: 404); // map to 404
        }

        return Ok(new WorkoutResponse(workout.Id, workout.Title, workout.Done)); // map to 200
    }

    // POST /api/workouts
    // 201 CREATED + Location -> WorkoutResponse
    // 400 BAD REQUEST -> ProblemDetails
    // 404 NOT FOUND -> ProblemDetails
    // 409 CONFLICT -> ProblemDetails
    [HttpPost]
    public async Task<ActionResult<WorkoutResponse>> CreateWorkout(
        CreateWorkoutRequest request, CancellationToken cancellationToken)
    {
        // fetch
        var customer = await db.Customers.FirstOrDefaultAsync(c => c.Id == request.CustomerId, cancellationToken);
        if (customer is null)
        {
            return Problem(
                detail: $"Customer {request.CustomerId} not found", 
                statusCode: 404); // map to 404
        }

        try
        {
            // TODO: ein doppelter Titel endet noch als 500 (Unique Index), das löst später der Service

            var workout = new Workout(customer, request.Title, false);
            db.Workouts.Add(workout);
            await db.SaveChangesAsync(cancellationToken);

            var response = new WorkoutResponse(workout.Id, workout.Title, workout.Done);
            return Created($"/api/workouts/{response.Id}", response); // map to 201
        }
        catch (ArgumentException exception)
        {
            // GUARD: die Domäne hat Nein gesagt
            return Problem(
                detail: exception.Message, 
                statusCode: 400); // map to 400
        }
        catch (BusinessException exception)
        {
            // RULE: die Domäne hat Nein gesagt
            return Problem(
                detail: exception.Message, 
                statusCode: 409); // map to 409
        }
    }

    // PUT /api/workouts/{id}
    // 200 OK -> WorkoutResponse
    // 400 BAD REQUEST -> ProblemDetails
    // 404 NOT FOUND -> ProblemDetails
    // 409 CONFLICT -> ProblemDetails
    [HttpPut("{id}")]
    public async Task<ActionResult<WorkoutResponse>> UpdateWorkout(
        long id, UpdateWorkoutRequest request, CancellationToken cancellationToken)
    {
        // fetch
        var workout = await db.Workouts.FirstOrDefaultAsync(w => w.Id == id, cancellationToken);
        if (workout is null)
        {
            return Problem(
                detail: $"Workout {id} not found", 
                statusCode: 404); // map to 404
        }

        try
        {
            // TODO: ein doppelter Titel endet noch als 500 (Unique Index), das löst später der Service

            workout.Rename(request.Title);
            workout.MarkDone(request.Done!.Value);

            // EF CORE: der Change Tracker kennt die Änderung, SaveChanges schreibt das Update
            await db.SaveChangesAsync(cancellationToken);

            return Ok(new WorkoutResponse(workout.Id, workout.Title, workout.Done)); // map to 200
        }
        catch (ArgumentException exception)
        {
            // GUARD: die Domäne hat Nein gesagt
            return Problem(
                detail: exception.Message, 
                statusCode: 400); // map to 400
        }
        catch (BusinessException exception)
        {
            // RULE: die Domäne hat Nein gesagt
            return Problem(
                detail: exception.Message, 
                statusCode: 409); // map to 409
        }
    }

    // DELETE /api/workouts/{id}
    // 204 NO CONTENT
    // 404 NOT FOUND -> ProblemDetails
    [HttpDelete("{id}")]
    public async Task<ActionResult> DeleteWorkout(
        long id, CancellationToken cancellationToken)
    {
        // fetch
        var workout = await db.Workouts.FirstOrDefaultAsync(w => w.Id == id, cancellationToken);
        if (workout is null)
        {
            return Problem(
                detail: $"Workout {id} not found", 
                statusCode: 404); // map to 404
        }

        // EF CORE: die Termine löscht die Datenbank mit (ON DELETE CASCADE)
        db.Workouts.Remove(workout);
        await db.SaveChangesAsync(cancellationToken);

        return NoContent(); // map to 204
    }

    // DELETE /api/workouts
    // 204 NO CONTENT
    [HttpDelete]
    public async Task<ActionResult> DeleteAllWorkouts(
        CancellationToken cancellationToken)
    {
        // EF CORE: die Termine löscht die Datenbank mit (ON DELETE CASCADE)
        await db.Workouts.ExecuteDeleteAsync(cancellationToken);

        return NoContent(); // map to 204
    }
}
