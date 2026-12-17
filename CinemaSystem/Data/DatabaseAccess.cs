using Microsoft.EntityFrameworkCore;
using CinemaSystem.Models;

namespace CinemaSystem.Data;

public class DatabaseAccess
{
    private readonly CinemaDbContext context;

    public DatabaseAccess(CinemaDbContext context)
    {
        this.context = context;
    }

    public Task<List<Film>> GetAllFilmsAsync()
    {
        return context.Films.OrderBy(film => film.FilmId).ToListAsync();
    }

    public async Task<Film> AddFilmAsync(CreateFilmRequest request)
    {
        var film = new Film
        {
            Title = request.Title,
            Genre = request.Genre,
            DurationMinutes = request.DurationMinutes
        };

        context.Films.Add(film);
        await context.SaveChangesAsync();
        return film;
    }

    public Task<List<Hall>> GetAllHallsAsync()
    {
        return context.Halls.OrderBy(hall => hall.HallId).ToListAsync();
    }

    public async Task<Hall> AddHallAsync(CreateHallRequest request)
    {
        var hall = new Hall
        {
            HallName = request.HallName,
            TotalSeats = request.TotalSeats
        };

        context.Halls.Add(hall);
        await context.SaveChangesAsync();
        return hall;
    }

    public async Task<List<Session>> GetAllSessionsAsync()
    {
        var sessions = await context.Sessions
            .OrderBy(session => session.StartTime)
            .ToListAsync();

        var films = await context.Films.ToDictionaryAsync(film => film.FilmId, film => film.Title);
        var halls = await context.Halls.ToDictionaryAsync(hall => hall.HallId);
        var ticketCounts = await context.Tickets
            .GroupBy(ticket => ticket.SessionId)
            .Select(ticketGroup => new { SessionId = ticketGroup.Key, Count = ticketGroup.Count() })
            .ToDictionaryAsync(item => item.SessionId, item => item.Count);

        foreach (var session in sessions)
        {
            session.FilmTitle = films.GetValueOrDefault(session.FilmId, string.Empty);
            if (halls.TryGetValue(session.HallId, out var hall))
            {
                session.HallName = hall.HallName;
                session.TotalSeats = hall.TotalSeats;
                session.AvailableSeats = hall.TotalSeats - ticketCounts.GetValueOrDefault(session.SessionId, 0);
            }
        }

        return sessions;
    }

    public async Task<Session> AddSessionAsync(CreateSessionRequest request)
    {
        var session = new Session
        {
            FilmId = request.FilmId,
            HallId = request.HallId,
            StartTime = request.StartTime,
            TicketPrice = request.TicketPrice
        };

        context.Sessions.Add(session);
        await context.SaveChangesAsync();
        return session;
    }

    public Task<List<Viewer>> GetAllViewersAsync()
    {
        return context.Viewers.OrderBy(viewer => viewer.ViewerId).ToListAsync();
    }

    public async Task<Viewer> AddViewerAsync(CreateViewerRequest request)
    {
        var viewer = new Viewer
        {
            FullName = request.FullName,
            PhoneNumber = request.PhoneNumber
        };

        context.Viewers.Add(viewer);
        await context.SaveChangesAsync();
        return viewer;
    }

    public async Task<List<TicketDetails>> GetAllTicketsAsync()
    {
        return await (
            from ticket in context.Tickets
            join session in context.Sessions on ticket.SessionId equals session.SessionId
            join film in context.Films on session.FilmId equals film.FilmId
            join hall in context.Halls on session.HallId equals hall.HallId
            join viewer in context.Viewers on ticket.ViewerId equals viewer.ViewerId
            orderby ticket.TicketId descending
            select new TicketDetails
            {
                TicketId = ticket.TicketId,
                FilmTitle = film.Title,
                HallName = hall.HallName,
                StartTime = session.StartTime,
                SeatNumber = ticket.SeatNumber,
                ViewerFullName = viewer.FullName,
                ViewerPhoneNumber = viewer.PhoneNumber,
                TicketPrice = session.TicketPrice,
                PurchasedAt = ticket.PurchasedAt
            }
        ).ToListAsync();
    }

    public Task<List<int>> GetOccupiedSeatsAsync(int sessionId)
    {
        return context.Tickets
            .Where(ticket => ticket.SessionId == sessionId)
            .OrderBy(ticket => ticket.SeatNumber)
            .Select(ticket => ticket.SeatNumber)
            .ToListAsync();
    }

    public Task<bool> IsSeatOccupiedAsync(int sessionId, int seatNumber)
    {
        return context.Tickets.AnyAsync(ticket => ticket.SessionId == sessionId && ticket.SeatNumber == seatNumber);
    }

    public async Task<Ticket> CreateTicketAsync(int sessionId, int viewerId, int seatNumber)
    {
        var ticket = new Ticket
        {
            SessionId = sessionId,
            ViewerId = viewerId,
            SeatNumber = seatNumber,
            PurchasedAt = DateTime.UtcNow
        };

        context.Tickets.Add(ticket);
        await context.SaveChangesAsync();
        return ticket;
    }

    public async Task<bool> DeleteTicketAsync(int ticketId)
    {
        var ticket = await context.Tickets.FindAsync(ticketId);
        if (ticket is null)
        {
            return false;
        }

        context.Tickets.Remove(ticket);
        await context.SaveChangesAsync();
        return true;
    }
}
