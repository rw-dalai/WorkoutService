using Microsoft.AspNetCore.Mvc;
using WorkoutService.Api.Dtos;
using WorkoutService.Api.Services;

namespace WorkoutService.Api.Controllers;

// ERROR: hier steht nur der Happy Path, die Fehler beantwortet der GlobalExceptionHandler
[ApiController]
[Route("api/workouts")]
public class WorkoutsController(WorkoutsService service) : ControllerBase
{
    // LOGIN: noch keiner, bis dahin gehört jedes neue Workout dem ersten Customer aus dem Seed
    private const long DefaultCustomerId = 1; // TODO: kommt später aus dem Login

    // GET /api/workouts
    // 200 OK -> List<WorkoutResponse>
    [HttpGet]
    public async Task<ActionResult<List<WorkoutResponse>>> GetAllWorkouts(CancellationToken cancellationToken)
    {
        var response = await service.GetWorkouts(cancellationToken);

        return Ok(response);
    }

    // GET /api/workouts/{id}
    // 200 OK -> WorkoutResponse
    // 404 NOT FOUND -> ProblemDetails
    [HttpGet("{id}")]
    public async Task<ActionResult<WorkoutResponse>> GetOneWorkout(long id, CancellationToken cancellationToken)
    {
        var response = await service.GetWorkout(id, cancellationToken);

        return Ok(response);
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
        var response = await service.AddWorkout(DefaultCustomerId, request, cancellationToken);

        return Created($"/api/workouts/{response.Id}", response);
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
        var response = await service.UpdateWorkout(id, request, cancellationToken);

        return Ok(response);
    }

    // DELETE /api/workouts/{id}
    // 204 NO CONTENT
    // 404 NOT FOUND -> ProblemDetails
    [HttpDelete("{id}")]
    public async Task<ActionResult> DeleteWorkout(long id, CancellationToken cancellationToken)
    {
        await service.DeleteWorkout(id, cancellationToken);

        return NoContent();
    }

    // DELETE /api/workouts
    // 204 NO CONTENT
    [HttpDelete]
    public async Task<ActionResult> DeleteAllWorkouts(CancellationToken cancellationToken)
    {
        await service.DeleteWorkouts(cancellationToken);

        return NoContent();
    }
}
