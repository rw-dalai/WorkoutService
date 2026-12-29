using Microsoft.AspNetCore.Mvc;
using WorkoutService.Api.Dtos;
using WorkoutService.Domain.Models;

namespace WorkoutService.Api.Controllers;

[ApiController]
[Route("api/workouts")]
public class WorkoutsController : ControllerBase
{
    // DATENBANK: noch keine, die Liste lebt im Speicher
    private static readonly List<Workout> Workouts =
    [
        new Workout("Push Ups", false),
        new Workout("Sleeping", true),
    ];

    // GET /api/workouts
    // 200 OK -> List<Workout>
    [HttpGet]
    public ActionResult<List<Workout>> GetAllWorkouts()
    {
        return Ok(Workouts); // map to 200
    }

    // GET /api/workouts/{id}
    // 200 OK -> Workout
    // 404 NOT FOUND
    [HttpGet("{id}")]
    public ActionResult<Workout> GetOneWorkout(Guid id)
    {
        // fetch
        var workout = Workouts.FirstOrDefault(workout => workout.Id == id);

        if (workout is null)
        {
            return NotFound(); // map to 404
        }

        return Ok(workout); // map to 200
    }

    // POST /api/workouts
    // 201 CREATED + Location -> Workout
    // 400 BAD REQUEST
    [HttpPost]
    public ActionResult<Workout> CreateWorkout(CreateWorkoutRequest request)
    {
        try
        {
            var workout = new Workout(request.Title, false);
            Workouts.Add(workout);

            return CreatedAtAction(nameof(GetOneWorkout), new { id = workout.Id }, workout); // map to 201
        }
        catch (ArgumentException)
        {
            return BadRequest(); // map to 400: die Domäne hat Nein gesagt
        }
    }

    // PUT /api/workouts/{id}
    // 200 OK -> Workout
    // 400 BAD REQUEST
    // 404 NOT FOUND
    [HttpPut("{id}")]
    public ActionResult<Workout> UpdateWorkout(Guid id, UpdateWorkoutRequest request)
    {
        // fetch
        var workout = Workouts.FirstOrDefault(workout => workout.Id == id);

        if (workout is null)
        {
            return NotFound(); // map to 404
        }

        try
        {
            workout.Rename(request.Title);
            workout.MarkDone(request.Done);

            return Ok(workout); // map to 200
        }
        catch (ArgumentException)
        {
            return BadRequest(); // map to 400: die Domäne hat Nein gesagt
        }
    }

    // DELETE /api/workouts/{id}
    // 204 NO CONTENT
    // 404 NOT FOUND
    [HttpDelete("{id}")]
    public ActionResult DeleteWorkout(Guid id)
    {
        // fetch
        var workout = Workouts.FirstOrDefault(workout => workout.Id == id);

        if (workout is null)
        {
            return NotFound(); // map to 404
        }

        Workouts.Remove(workout);

        return NoContent(); // map to 204
    }

    // DELETE /api/workouts
    // 204 NO CONTENT
    [HttpDelete]
    public ActionResult DeleteAllWorkouts()
    {
        Workouts.Clear();

        return NoContent(); // map to 204
    }
}
