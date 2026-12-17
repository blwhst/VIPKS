namespace CinemaSystem.Models;

public record BuyTicketRequest(int SessionId, int SeatNumber, string ViewerFullName, string ViewerPhoneNumber);
