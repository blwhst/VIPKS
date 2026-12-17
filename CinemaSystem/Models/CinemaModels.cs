namespace CinemaSystem.Models;

public class Film
{
    public int FilmId { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Genre { get; set; } = string.Empty;
    public int DurationMinutes { get; set; }
}

public class Hall
{
    public int HallId { get; set; }
    public string HallName { get; set; } = string.Empty;
    public int TotalSeats { get; set; }
}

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

public class Viewer
{
    public int ViewerId { get; set; }
    public string FullName { get; set; } = string.Empty;
    public string PhoneNumber { get; set; } = string.Empty;
}

public class Ticket
{
    public int TicketId { get; set; }
    public int SessionId { get; set; }
    public int ViewerId { get; set; }
    public int SeatNumber { get; set; }
    public DateTime PurchasedAt { get; set; }
}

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

public record CreateFilmRequest(string Title, string Genre, int DurationMinutes);

public record CreateHallRequest(string HallName, int TotalSeats);

public record CreateSessionRequest(int FilmId, int HallId, DateTime StartTime, decimal TicketPrice);

public record CreateViewerRequest(string FullName, string PhoneNumber);

public record BuyTicketRequest(int SessionId, int SeatNumber, string ViewerFullName, string ViewerPhoneNumber);
