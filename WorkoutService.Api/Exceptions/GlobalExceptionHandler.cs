using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using Microsoft.AspNetCore.WebUtilities;
using WorkoutService.Domain.Exceptions;

namespace WorkoutService.Api.Exceptions;

// - In ASP.NET Core führen zwei Wege in diese Klasse, siehe Program.cs
//   Path 1: Body oder DTO ungültig -> [ApiController] antwortet vor der Action, ohne Exception -> InvalidRequest
//   Path 2: Exception aus Service oder Domain -> UseExceptionHandler -> TryHandleAsync
// - Unerwartete Fehler (500) und 404, 405 des Routings beantwortet das Framework selbst.

// PROBLEM DETAILS: RFC 9457, Beispiel für POST /api/workouts mit {"title":"  ab  "}
// {
//   "type": "about:blank",
//   "title": "Bad Request",
//   "status": 400,
//   "detail": "Validation failed",
//   "instance": "/api/workouts",
//   "errors": { "title": ["Title must have at least 3 characters"] }
// }

// - Das Frontend liest die Meldung im API Layer aus diesem Body und zeigt sie als Toast
//   errors vorhanden -> die Meldungen je Feld, z.B. errors.title[0]
//   sonst            -> detail, z.B. "A workout with this title already exists"

public class GlobalExceptionHandler(ILogger<GlobalExceptionHandler> logger) : IExceptionHandler
{
    // --- Path 1: Invalid Request (no exception) ---

    // VALIDATION: Body nicht lesbar (Fehler im Client) oder eine Annotation lehnt ein Feld des DTO ab (Eingabe des Users) -> 400
    public static IActionResult InvalidRequest(ActionContext context)
    {
        var state = context.ModelState;
        var path = context.HttpContext.Request.Path;

        // JSON: Key "" heißt leerer Body, "$" oder "$.title" ist die Stelle, an der das Lesen des JSON scheitert
        var unreadable = state.Keys.Any(key => key == "" || key.StartsWith('$'));
        var problem = unreadable ? InvalidBody(path) : ValidationFailed(path, state);
        return new JsonResult(problem) { StatusCode = 400, ContentType = "application/problem+json" };
    }

    // --- Path 2: Exceptions ---

    // Service oder Domain werfen eine Exception -> Status laut switch
    public async ValueTask<bool> TryHandleAsync(HttpContext http, Exception exception, CancellationToken cancellationToken)
    {
        int? status = exception switch
        {
            ArgumentException => StatusCodes.Status400BadRequest, // Die Domäne lehnt ein Argument ab -> 400
            ForbiddenException => StatusCodes.Status403Forbidden, // Darfst du nicht -> 403
            NotFoundException => StatusCodes.Status404NotFound, // Gibt es nicht -> 404
            BusinessException => StatusCodes.Status409Conflict, // Business Regel verletzt -> 409
            _ => null
        };

        // Alles andere ist unerwartet -> 500, der Grund steht nur im Log, es antwortet UseExceptionHandler
        if (status is null)
            return false;

        var problem = Reject(status.Value, exception, http.Request.Path);
        http.Response.StatusCode = status.Value;
        await http.Response.WriteAsJsonAsync(problem, options: null, "application/problem+json", cancellationToken);
        return true;
    }

    // --- Problem Details ---

    // Path 1: eine Annotation lehnt ein Feld des DTO ab -> errors nennt je Feld eine Liste von Texten
    private static ProblemDetails ValidationFailed(string path, ModelStateDictionary state)
    {
        var errors = state
            .Where(entry => entry.Value!.Errors.Count > 0)
            .ToDictionary(entry => entry.Key,
                entry => entry.Value!.Errors.Select(error => error.ErrorMessage).ToArray());

        var problem = Problem(400, "Validation failed", path);
        problem.Extensions["errors"] = errors;
        return problem;
    }

    // Path 1: System.Text.Json kann den Body nicht lesen (leer, kein JSON, Pflichtfeld fehlt oder null, falscher Typ, unbekanntes Feld) -> ohne errors
    private static ProblemDetails InvalidBody(string path)
    {
        return Problem(400, "Invalid request body", path);
    }

    // Path 2: Service oder Domain werfen eine Exception -> gewollte Ablehnung, eine Zeile WARN ohne Stack Trace
    private ProblemDetails Reject(int status, Exception exception, string path)
    {
        logger.LogWarning("Request rejected with {Status}: {Detail}", status, exception.Message);
        return Problem(status, exception.Message, path);
    }

    // Path 1 und 2: jede Antwort baut auf dieser Grundform mit fünf Feldern auf
    private static ProblemDetails Problem(int status, string detail, string path) => new()
    {
        Type = "about:blank",
        Title = ReasonPhrases.GetReasonPhrase(status),
        Status = status,
        Detail = detail,
        Instance = path
    };
}
