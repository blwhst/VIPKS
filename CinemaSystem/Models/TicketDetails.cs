namespace CinemaSystem.Models;

public class TicketDetails
{
    public int TicketId { get; set; }
    public string FilmTitle { get; set; } = string.Empty;
    public string HallName { get; set; } = string.Empty;
    public DateTime StartTime { get; set; }
    public int SeatNumber { get; set; }
    public string ViewerFullName { get; set; } = string.Empty;
    public string ViewerPhoneNumber { get; set; } = string.Empty;
    public decimal TicketPrice { get; set; }
    public DateTime PurchasedAt { get; set; }
}
