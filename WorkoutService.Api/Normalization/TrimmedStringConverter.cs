using System.Text.Json;
using System.Text.Json.Serialization;

namespace WorkoutService.Api.Normalization;

// NORMALIZATION: alle JSON-Strings vor der DTO-Validierung trimmen, die Ausgabe bleibt unverändert.
// TODO: vor dem Login Passwörter unverändert einlesen.
public sealed class TrimmedStringConverter : JsonConverter<string>
{
    public override string? Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
        => reader.GetString()?.Trim();

    public override void Write(Utf8JsonWriter writer, string value, JsonSerializerOptions options)
        => writer.WriteStringValue(value);
}
