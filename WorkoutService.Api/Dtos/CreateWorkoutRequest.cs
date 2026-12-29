namespace WorkoutService.Api.Dtos;

public record CreateWorkoutRequest
{
    public required string Title { get; init; }
}
