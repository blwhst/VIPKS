using CinemaSystem.Data;
using CinemaSystem.Models;

namespace CinemaSystem.Modules;

public static class FilmsModule
{
    public static void MapFilmsEndpoints(this WebApplication app)
    {
        app.MapGet("/api/films", async (DatabaseAccess database) =>
        {
            var films = await database.GetAllFilmsAsync();
            return Results.Ok(films);
        });

        app.MapPost("/api/films", async (CreateFilmRequest request, DatabaseAccess database) =>
        {
            if (string.IsNullOrWhiteSpace(request.Title))
            {
                return Results.BadRequest(new { message = "Введите название фильма" });
            }

            if (string.IsNullOrWhiteSpace(request.Genre))
            {
                return Results.BadRequest(new { message = "Введите жанр фильма" });
            }

            if (request.DurationMinutes <= 0)
            {
                return Results.BadRequest(new { message = "Длительность фильма должна быть больше 0" });
            }

            var createdFilm = await database.AddFilmAsync(request);
            return Results.Created($"/api/films/{createdFilm.FilmId}", createdFilm);
        });
    }
}
