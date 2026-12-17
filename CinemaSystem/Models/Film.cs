namespace CinemaSystem.Models;

public class Film
{
    public int FilmId { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Genre { get; set; } = string.Empty;
    public int DurationMinutes { get; set; }
}
