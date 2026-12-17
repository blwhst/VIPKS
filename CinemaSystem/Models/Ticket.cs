namespace CinemaSystem.Models;

public class Ticket
{
    public int TicketId { get; set; }
    public int SessionId { get; set; }
    public int ViewerId { get; set; }
    public int SeatNumber { get; set; }
    public DateTime PurchasedAt { get; set; }
}
