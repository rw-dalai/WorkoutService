namespace WorkoutService.Domain.Models;

public class Workout
{
    public Guid Id { get; init; } = Guid.CreateVersion7();

    public string Title { get; private set; }

    public bool Done { get; private set; }

    public Workout(string title, bool done)
    {
        Title = CheckedTitle(title);
        Done = done;
    }

    public void Rename(string title)
    {
        Title = CheckedTitle(title);
    }

    public void MarkDone(bool done)
    {
        Done = done;
    }

    private static string CheckedTitle(string title)
    {
        var trimmedTitle = title.Trim();

        ArgumentOutOfRangeException.ThrowIfLessThan(trimmedTitle.Length, 3);

        return trimmedTitle;
    }
}
