using CinemaSystem.Data;
using CinemaSystem.Models;

namespace CinemaSystem.Modules;

public static class SessionsModule
{
    public static void MapSessionsEndpoints(this WebApplication app)
    {
        app.MapGet("/api/sessions", async (DatabaseAccess database) =>
        {
            var sessions = await database.GetAllSessionsAsync();
            return Results.Ok(sessions);
        });

        app.MapGet("/api/sessions/{id:int}/occupied-seats", async (int id, DatabaseAccess database) =>
        {
            var seats = await database.GetOccupiedSeatsAsync(id);
            return Results.Ok(seats);
        });

        app.MapPost("/api/sessions", async (CreateSessionRequest request, DatabaseAccess database) =>
        {
            if (request.FilmId <= 0 || request.HallId <= 0)
            {
                return Results.BadRequest(new { message = "Выберите фильм и зал" });
            }

            if (request.StartTime == default)
            {
                return Results.BadRequest(new { message = "Укажите дату и время сеанса" });
            }

            if (request.TicketPrice <= 0)
            {
                return Results.BadRequest(new { message = "Цена билета должна быть больше 0" });
            }

            var createdSession = await database.AddSessionAsync(request);
            return Results.Created($"/api/sessions/{createdSession.SessionId}", createdSession);
        });
    }
}
