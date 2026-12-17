using Npgsql;
using CinemaSystem.Models;

namespace CinemaSystem.Data;

public class DatabaseAccess
{
    private readonly string connectionString;

    public DatabaseAccess(IConfiguration configuration)
    {
        connectionString = configuration.GetConnectionString("PostgreSqlConnection")
            ?? throw new InvalidOperationException("Connection string 'PostgreSqlConnection' not found.");
    }

    private NpgsqlConnection CreateConnection()
    {
        return new NpgsqlConnection(connectionString);
    }

    public async Task<List<Film>> GetAllFilmsAsync()
    {
        var films = new List<Film>();
        await using var connection = CreateConnection();
        await connection.OpenAsync();

        const string sql = "SELECT film_id, title, genre, duration_minutes FROM films ORDER BY film_id";
        await using var command = new NpgsqlCommand(sql, connection);
        await using var reader = await command.ExecuteReaderAsync();

        while (await reader.ReadAsync())
        {
            films.Add(new Film
            {
                FilmId = reader.GetInt32(0),
                Title = reader.GetString(1),
                Genre = reader.GetString(2),
                DurationMinutes = reader.GetInt32(3)
            });
        }

        return films;
    }

    public async Task<Film> AddFilmAsync(CreateFilmRequest request)
    {
        await using var connection = CreateConnection();
        await connection.OpenAsync();

        const string sql = """
            INSERT INTO films (title, genre, duration_minutes)
            VALUES (@title, @genre, @durationMinutes)
            RETURNING film_id
            """;

        await using var command = new NpgsqlCommand(sql, connection);
        command.Parameters.AddWithValue("title", request.Title);
        command.Parameters.AddWithValue("genre", request.Genre);
        command.Parameters.AddWithValue("durationMinutes", request.DurationMinutes);

        var filmId = (int)(await command.ExecuteScalarAsync())!;
        return new Film
        {
            FilmId = filmId,
            Title = request.Title,
            Genre = request.Genre,
            DurationMinutes = request.DurationMinutes
        };
    }

    public async Task<List<Hall>> GetAllHallsAsync()
    {
        var halls = new List<Hall>();
        await using var connection = CreateConnection();
        await connection.OpenAsync();

        const string sql = "SELECT hall_id, hall_name, total_seats FROM halls ORDER BY hall_id";
        await using var command = new NpgsqlCommand(sql, connection);
        await using var reader = await command.ExecuteReaderAsync();

        while (await reader.ReadAsync())
        {
            halls.Add(new Hall
            {
                HallId = reader.GetInt32(0),
                HallName = reader.GetString(1),
                TotalSeats = reader.GetInt32(2)
            });
        }

        return halls;
    }

    public async Task<Hall> AddHallAsync(CreateHallRequest request)
    {
        await using var connection = CreateConnection();
        await connection.OpenAsync();

        const string sql = """
            INSERT INTO halls (hall_name, total_seats)
            VALUES (@hallName, @totalSeats)
            RETURNING hall_id
            """;

        await using var command = new NpgsqlCommand(sql, connection);
        command.Parameters.AddWithValue("hallName", request.HallName);
        command.Parameters.AddWithValue("totalSeats", request.TotalSeats);

        var hallId = (int)(await command.ExecuteScalarAsync())!;
        return new Hall
        {
            HallId = hallId,
            HallName = request.HallName,
            TotalSeats = request.TotalSeats
        };
    }

    public async Task<List<Session>> GetAllSessionsAsync()
    {
        var sessions = new List<Session>();
        await using var connection = CreateConnection();
        await connection.OpenAsync();

        const string sql = """
            SELECT s.session_id, s.film_id, f.title, s.hall_id, h.hall_name,
                   h.total_seats, h.total_seats - COUNT(t.ticket_id)::int AS available_seats,
                   s.start_time, s.ticket_price
            FROM sessions s
            JOIN films f ON f.film_id = s.film_id
            JOIN halls h ON h.hall_id = s.hall_id
            LEFT JOIN tickets t ON t.session_id = s.session_id
            GROUP BY s.session_id, f.title, h.hall_name, h.total_seats
            ORDER BY s.start_time
            """;

        await using var command = new NpgsqlCommand(sql, connection);
        await using var reader = await command.ExecuteReaderAsync();

        while (await reader.ReadAsync())
        {
            sessions.Add(new Session
            {
                SessionId = reader.GetInt32(0),
                FilmId = reader.GetInt32(1),
                FilmTitle = reader.GetString(2),
                HallId = reader.GetInt32(3),
                HallName = reader.GetString(4),
                TotalSeats = reader.GetInt32(5),
                AvailableSeats = reader.GetInt32(6),
                StartTime = reader.GetDateTime(7),
                TicketPrice = reader.GetDecimal(8)
            });
        }

        return sessions;
    }

    public async Task<Session> AddSessionAsync(CreateSessionRequest request)
    {
        await using var connection = CreateConnection();
        await connection.OpenAsync();

        const string sql = """
            INSERT INTO sessions (film_id, hall_id, start_time, ticket_price)
            VALUES (@filmId, @hallId, @startTime, @ticketPrice)
            RETURNING session_id
            """;

        await using var command = new NpgsqlCommand(sql, connection);
        command.Parameters.AddWithValue("filmId", request.FilmId);
        command.Parameters.AddWithValue("hallId", request.HallId);
        command.Parameters.AddWithValue("startTime", request.StartTime);
        command.Parameters.AddWithValue("ticketPrice", request.TicketPrice);

        var sessionId = (int)(await command.ExecuteScalarAsync())!;
        return new Session
        {
            SessionId = sessionId,
            FilmId = request.FilmId,
            HallId = request.HallId,
            StartTime = request.StartTime,
            TicketPrice = request.TicketPrice
        };
    }

    public async Task<List<Viewer>> GetAllViewersAsync()
    {
        var viewers = new List<Viewer>();
        await using var connection = CreateConnection();
        await connection.OpenAsync();

        const string sql = "SELECT viewer_id, full_name, phone_number FROM viewers ORDER BY viewer_id";
        await using var command = new NpgsqlCommand(sql, connection);
        await using var reader = await command.ExecuteReaderAsync();

        while (await reader.ReadAsync())
        {
            viewers.Add(new Viewer
            {
                ViewerId = reader.GetInt32(0),
                FullName = reader.GetString(1),
                PhoneNumber = reader.GetString(2)
            });
        }

        return viewers;
    }

    public async Task<Viewer> AddViewerAsync(CreateViewerRequest request)
    {
        await using var connection = CreateConnection();
        await connection.OpenAsync();

        const string sql = """
            INSERT INTO viewers (full_name, phone_number)
            VALUES (@fullName, @phoneNumber)
            RETURNING viewer_id
            """;

        await using var command = new NpgsqlCommand(sql, connection);
        command.Parameters.AddWithValue("fullName", request.FullName);
        command.Parameters.AddWithValue("phoneNumber", request.PhoneNumber);

        var viewerId = (int)(await command.ExecuteScalarAsync())!;
        return new Viewer
        {
            ViewerId = viewerId,
            FullName = request.FullName,
            PhoneNumber = request.PhoneNumber
        };
    }

    public async Task<List<TicketDetails>> GetAllTicketsAsync()
    {
        var tickets = new List<TicketDetails>();
        await using var connection = CreateConnection();
        await connection.OpenAsync();

        const string sql = """
            SELECT t.ticket_id, f.title, h.hall_name, s.start_time, t.seat_number,
                   v.full_name, v.phone_number, s.ticket_price, t.purchased_at
            FROM tickets t
            JOIN sessions s ON s.session_id = t.session_id
            JOIN films f ON f.film_id = s.film_id
            JOIN halls h ON h.hall_id = s.hall_id
            JOIN viewers v ON v.viewer_id = t.viewer_id
            ORDER BY t.ticket_id DESC
            """;

        await using var command = new NpgsqlCommand(sql, connection);
        await using var reader = await command.ExecuteReaderAsync();

        while (await reader.ReadAsync())
        {
            tickets.Add(new TicketDetails
            {
                TicketId = reader.GetInt32(0),
                FilmTitle = reader.GetString(1),
                HallName = reader.GetString(2),
                StartTime = reader.GetDateTime(3),
                SeatNumber = reader.GetInt32(4),
                ViewerFullName = reader.GetString(5),
                ViewerPhoneNumber = reader.GetString(6),
                TicketPrice = reader.GetDecimal(7),
                PurchasedAt = reader.GetDateTime(8)
            });
        }

        return tickets;
    }

    public async Task<List<int>> GetOccupiedSeatsAsync(int sessionId)
    {
        var seats = new List<int>();
        await using var connection = CreateConnection();
        await connection.OpenAsync();

        const string sql = "SELECT seat_number FROM tickets WHERE session_id = @sessionId ORDER BY seat_number";
        await using var command = new NpgsqlCommand(sql, connection);
        command.Parameters.AddWithValue("sessionId", sessionId);
        await using var reader = await command.ExecuteReaderAsync();

        while (await reader.ReadAsync())
        {
            seats.Add(reader.GetInt32(0));
        }

        return seats;
    }

    public async Task<bool> IsSeatOccupiedAsync(int sessionId, int seatNumber)
    {
        await using var connection = CreateConnection();
        await connection.OpenAsync();

        const string sql = "SELECT EXISTS(SELECT 1 FROM tickets WHERE session_id = @sessionId AND seat_number = @seatNumber)";
        await using var command = new NpgsqlCommand(sql, connection);
        command.Parameters.AddWithValue("sessionId", sessionId);
        command.Parameters.AddWithValue("seatNumber", seatNumber);

        return (bool)(await command.ExecuteScalarAsync())!;
    }

    public async Task<Ticket> CreateTicketAsync(int sessionId, int viewerId, int seatNumber)
    {
        await using var connection = CreateConnection();
        await connection.OpenAsync();

        const string sql = """
            INSERT INTO tickets (session_id, viewer_id, seat_number)
            VALUES (@sessionId, @viewerId, @seatNumber)
            RETURNING ticket_id, purchased_at
            """;

        await using var command = new NpgsqlCommand(sql, connection);
        command.Parameters.AddWithValue("sessionId", sessionId);
        command.Parameters.AddWithValue("viewerId", viewerId);
        command.Parameters.AddWithValue("seatNumber", seatNumber);

        await using var reader = await command.ExecuteReaderAsync();
        await reader.ReadAsync();

        return new Ticket
        {
            TicketId = reader.GetInt32(0),
            SessionId = sessionId,
            ViewerId = viewerId,
            SeatNumber = seatNumber,
            PurchasedAt = reader.GetDateTime(1)
        };
    }

    public async Task<bool> DeleteTicketAsync(int ticketId)
    {
        await using var connection = CreateConnection();
        await connection.OpenAsync();

        const string sql = "DELETE FROM tickets WHERE ticket_id = @ticketId";
        await using var command = new NpgsqlCommand(sql, connection);
        command.Parameters.AddWithValue("ticketId", ticketId);

        var rowsAffected = await command.ExecuteNonQueryAsync();
        return rowsAffected > 0;
    }
}
