# WorkoutService

Das Backend der Workout App: ASP.NET Core, Port 5281, nur lokal erreichbar.

- **Controller:** nimmt den Request an, ruft den `WorkoutsService`, antwortet. Kein try/catch.
- **Service:** ein Use Case je Methode. Hier liegen Regeln, Transaktion und Log.
- **Datenbank:** SQLite als Datei, `WorkoutService.Api/workout.db`.
- **Fehler:** Der `GlobalExceptionHandler` antwortet immer mit Problem Details. Der Grund eines 500 steht nur im Log.

## Drei Umgebungen

```text
Basis (= Produktion)      appsettings.json
 ├── Entwicklung          appsettings.Development.json, IsDevelopment() in Program.cs    Basis plus Komfort
 └── Test                 WorkoutApiFactory                                              Basis plus Datenbank im Speicher
```

| | Test | Entwicklung | Produktion |
|---|---|---|---|
| Umgebung | `Testing` | `Development` | `Production` |
| Schalter | `UseEnvironment("Testing")` in der `WorkoutApiFactory` | `Properties/launchSettings.json` | nichts angeben |
| Datenbank | im Speicher | Datei | Datei |
| Beim Start | je Testmethode eine neue Datenbank | Datei gelöscht und neu angelegt | nichts gelöscht |
| Daten | Fresh Fixture der Testklasse | `DatabaseSeeder` | wachsen über die Zeit |
| Scalar | aus | `http://localhost:5281/scalar` | aus |
| Log | wie Produktion | dazu SQL und jeder Request | Start, Ergebnisse, Fehler |

## Starten

Alle Befehle im Ordner `WorkoutService.Api`.

| Womit | Entwicklung | Produktion |
|---|---|---|
| dotnet run | `dotnet run` | `dotnet run -e ASPNETCORE_ENVIRONMENT=Production` |
| DLL | `ASPNETCORE_ENVIRONMENT=Development dotnet bin/Debug/net10.0/WorkoutService.Api.dll --urls http://localhost:5281` | `dotnet bin/Debug/net10.0/WorkoutService.Api.dll --urls http://localhost:5281` |
| Rider | Run Configuration des Profils `http` | dieselbe, unter „Environment variables" `ASPNETCORE_ENVIRONMENT=Production` |

- **DLL:** vorher einmal bauen mit `dotnet build`. Sie liest `launchSettings.json` nicht, ohne Angabe gilt Produktion.
- **Rider:** Der grüne Pfeil startet das Profil aus `launchSettings.json`, also die Entwicklung.

## Prüfen

- `http://localhost:5281/api/workouts` zeigt in der Entwicklung zwei Workouts, in der Produktion `[]`.
- `http://localhost:5281/scalar` zeigt in der Entwicklung den API Contract.
- Im Log steht beim Start `Hosting environment: Development` oder `Hosting environment: Production`.

## Tests

Im Ordner `WorkoutService`: `dotnet test`
