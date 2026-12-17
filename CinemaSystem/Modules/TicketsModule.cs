using CinemaSystem.Data;
using CinemaSystem.Models;

namespace CinemaSystem.Modules;

public static class TicketsModule
{
    public static void MapTicketsEndpoints(this WebApplication app)
    {
        app.MapGet("/api/tickets", async (DatabaseAccess database) =>
        {
            var tickets = await database.GetAllTicketsAsync();
            return Results.Ok(tickets);
        });

        app.MapPost("/api/tickets", async (BuyTicketRequest request, DatabaseAccess database) =>
        {
            if (request.SeatNumber < 1)
            {
                return Results.BadRequest(new { message = "Номер места должен быть больше 0" });
            }

            if (string.IsNullOrWhiteSpace(request.ViewerFullName) || request.ViewerFullName.Trim().Length < 3 || request.ViewerFullName.Any(char.IsDigit))
            {
                return Results.BadRequest(new { message = "Введите корректное ФИО зрителя (без цифр, минимум 3 символа)" });
            }

            var phone = request.ViewerPhoneNumber?.Trim() ?? string.Empty;
            var digits = new string(phone.Where(char.IsDigit).ToArray());
            var startsCorrectly = phone.StartsWith("+7") || phone.StartsWith("8");
            if (!startsCorrectly || digits.Length != 11)
            {
                return Results.BadRequest(new { message = "Телефон должен начинаться с +7 или 8 и содержать 11 цифр" });
            }

            var isOccupied = await database.IsSeatOccupiedAsync(request.SessionId, request.SeatNumber);
            if (isOccupied)
            {
                return Results.Conflict(new { message = "Место занято" });
            }

            var viewer = await database.AddViewerAsync(new CreateViewerRequest(
                request.ViewerFullName,
                phone));

            var ticket = await database.CreateTicketAsync(request.SessionId, viewer.ViewerId, request.SeatNumber);
            return Results.Created($"/api/tickets/{ticket.TicketId}", ticket);
        });

        app.MapDelete("/api/tickets/{id:int}", async (int id, DatabaseAccess database) =>
        {
            var deleted = await database.DeleteTicketAsync(id);
            if (!deleted)
            {
                return Results.NotFound(new { message = "Билет не найден" });
            }

            return Results.Ok(new { message = "Билет возвращён" });
        });
    }
}
