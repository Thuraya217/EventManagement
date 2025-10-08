
using EventManagement.Models;
using Microsoft.EntityFrameworkCore;


namespace EventManagement
{
    public class EventDBContext : DbContext
    {
        // Define DbSet properties for each entity
        public DbSet<Event> Events { get; set; }
        public DbSet<Attendee> Attendees { get; set; }

        // Configure the database connection
        public EventDBContext(DbContextOptions<EventDBContext> options)
            : base(options)
        {
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // Configure unique constraint on Email field in Attendee entity
            modelBuilder.Entity<Attendee>()
                .HasIndex(e => e.Email)
                .IsUnique();
            base.OnModelCreating(modelBuilder);

            // Seed Events
            modelBuilder.Entity<Event>().HasData(
        new Event
        {
            EventId = 1,
            Title = "Tech Conference 2025",
            Description = "Annual technology conference covering AI, cloud, and development.",
            Date = new DateTime(2025, 11, 1),
            Location = "Muscat",
            MaxAttendees = 200
        },
        new Event
        {
            EventId = 2,
            Title = "Music Festival",
            Description = "A two-day festival with live music from top artists.",
            Date = new DateTime(2025, 12, 15),
            Location = "Salalah",
            MaxAttendees = 300
        }
        );

            // Seed Attendees
            modelBuilder.Entity<Attendee>().HasData(
                new Attendee
                {
                    AttendeeId = 1,
                    FullName = "Ali Al-Busaidi",
                    Email = "ali@example.com",
                    Phone = "96891234567",
                    RegisteredAt = new DateTime(2025, 10, 8, 10, 0, 0),
                    EventId = 1
                },
                new Attendee
                {
                    AttendeeId = 2,
                    FullName = "Fatima Al-Harthy",
                    Email = "fatima@example.com",
                    Phone = "96898765432",
                    RegisteredAt = new DateTime(2025, 10, 8, 10, 5, 0),
                    EventId = 1
                }
            );
        }
    }
}
