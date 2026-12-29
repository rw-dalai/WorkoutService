using System.Text.RegularExpressions;

namespace WorkoutService.Domain.Models.Shared;

// INVARIANT: gültige Adresse, klein geschrieben
public record Email
{
    // REGEX: absichtlich einfach, etwas@etwas.etwas
    private static readonly Regex EmailPattern = new(@"^[^@\s]+@[^@\s]+\.[^@\s]+$");

    public string Value { get; }

    public Email(string value)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(value);
        var email = value.Trim().ToLowerInvariant();

        // GUARD: ThrowIf kennt kein Muster, darum hier if und throw
        if (!EmailPattern.IsMatch(email))
        {
            throw new ArgumentException($"email must be a valid email address, but was {email}");
        }

        Value = email;
    }
}
