namespace CinemaSystem.Models;

public record CreateSessionRequest(int FilmId, int HallId, DateTime StartTime, decimal TicketPrice);
