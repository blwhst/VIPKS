using Microsoft.EntityFrameworkCore;
using CinemaSystem.Models;

namespace CinemaSystem.Data;

public class CinemaDbContext : DbContext
{
    public CinemaDbContext(DbContextOptions<CinemaDbContext> options) : base(options)
    {
    }

    public DbSet<Film> Films => Set<Film>();
    public DbSet<Hall> Halls => Set<Hall>();
    public DbSet<Session> Sessions => Set<Session>();
    public DbSet<Viewer> Viewers => Set<Viewer>();
    public DbSet<Ticket> Tickets => Set<Ticket>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Film>(entity =>
        {
            entity.ToTable("films");
            entity.HasKey(film => film.FilmId);
            entity.Property(film => film.FilmId).HasColumnName("film_id");
            entity.Property(film => film.Title).HasColumnName("title");
            entity.Property(film => film.Genre).HasColumnName("genre");
            entity.Property(film => film.DurationMinutes).HasColumnName("duration_minutes");
        });

        modelBuilder.Entity<Hall>(entity =>
        {
            entity.ToTable("halls");
            entity.HasKey(hall => hall.HallId);
            entity.Property(hall => hall.HallId).HasColumnName("hall_id");
            entity.Property(hall => hall.HallName).HasColumnName("hall_name");
            entity.Property(hall => hall.TotalSeats).HasColumnName("total_seats");
        });

        modelBuilder.Entity<Session>(entity =>
        {
            entity.ToTable("sessions");
            entity.HasKey(session => session.SessionId);
            entity.Property(session => session.SessionId).HasColumnName("session_id");
            entity.Property(session => session.FilmId).HasColumnName("film_id");
            entity.Property(session => session.HallId).HasColumnName("hall_id");
            entity.Property(session => session.StartTime).HasColumnName("start_time");
            entity.Property(session => session.TicketPrice).HasColumnName("ticket_price");
            entity.Ignore(session => session.FilmTitle);
            entity.Ignore(session => session.HallName);
            entity.Ignore(session => session.TotalSeats);
            entity.Ignore(session => session.AvailableSeats);
        });

        modelBuilder.Entity<Viewer>(entity =>
        {
            entity.ToTable("viewers");
            entity.HasKey(viewer => viewer.ViewerId);
            entity.Property(viewer => viewer.ViewerId).HasColumnName("viewer_id");
            entity.Property(viewer => viewer.FullName).HasColumnName("full_name");
            entity.Property(viewer => viewer.PhoneNumber).HasColumnName("phone_number");
        });

        modelBuilder.Entity<Ticket>(entity =>
        {
            entity.ToTable("tickets");
            entity.HasKey(ticket => ticket.TicketId);
            entity.Property(ticket => ticket.TicketId).HasColumnName("ticket_id");
            entity.Property(ticket => ticket.SessionId).HasColumnName("session_id");
            entity.Property(ticket => ticket.ViewerId).HasColumnName("viewer_id");
            entity.Property(ticket => ticket.SeatNumber).HasColumnName("seat_number");
            entity.Property(ticket => ticket.PurchasedAt).HasColumnName("purchased_at");
        });
    }
}
