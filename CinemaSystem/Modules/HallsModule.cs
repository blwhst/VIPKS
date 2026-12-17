using CinemaSystem.Data;
using CinemaSystem.Models;

namespace CinemaSystem.Modules;

public static class HallsModule
{
    public static void MapHallsEndpoints(this WebApplication app)
    {
        app.MapGet("/api/halls", async (DatabaseAccess database) =>
        {
            var halls = await database.GetAllHallsAsync();
            return Results.Ok(halls);
        });

        app.MapPost("/api/halls", async (CreateHallRequest request, DatabaseAccess database) =>
        {
            if (string.IsNullOrWhiteSpace(request.HallName))
            {
                return Results.BadRequest(new { message = "Введите номер зала" });
            }

            if (request.TotalSeats <= 0)
            {
                return Results.BadRequest(new { message = "Число мест должно быть больше 0" });
            }

            var normalizedName = int.TryParse(request.HallName.Trim(), out var hallNumber)
                ? $"Зал {hallNumber}"
                : request.HallName.Trim();

            var createdHall = await database.AddHallAsync(new CreateHallRequest(normalizedName, request.TotalSeats));
            return Results.Created($"/api/halls/{createdHall.HallId}", createdHall);
        });
    }
}
