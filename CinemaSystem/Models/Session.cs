namespace CinemaSystem.Models;

public class Session
{
    public int SessionId { get; set; }
    public int FilmId { get; set; }
    public string FilmTitle { get; set; } = string.Empty;
    public int HallId { get; set; }
    public string HallName { get; set; } = string.Empty;
    public int TotalSeats { get; set; }
    public int AvailableSeats { get; set; }
    public DateTime StartTime { get; set; }
    public decimal TicketPrice { get; set; }
}
