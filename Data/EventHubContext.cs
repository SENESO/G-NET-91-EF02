using EF02.Data.Configurations;
using EF02.Models;
using Microsoft.EntityFrameworkCore;

namespace EF02.Data
{
    public class EventHubContext : DbContext
    {
        public DbSet<Organizer> Organizers { get; set; }
        public DbSet<OrganizerProfile> OrganizerProfiles { get; set; }
        public DbSet<Event> Events { get; set; }
        public DbSet<Attendee> Attendees { get; set; }
        public DbSet<Badge> Badges { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer("Server=.;Database=EventHub;Trusted_Connection=True;TrustServerCertificate=True");
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // OrganizerProfile configured here with the Fluent API.
            modelBuilder.Entity<OrganizerProfile>(entity =>
            {
                entity.HasKey(p => p.Id);

                entity.Property(p => p.Bio)
                    .HasMaxLength(500);

                entity.Property(p => p.WebsiteUrl)
                    .HasMaxLength(200);

                entity.Property(p => p.LogoUrl)
                    .HasMaxLength(200);

                entity.HasOne(p => p.Organizer)
                    .WithOne(o => o.Profile)
                    .HasForeignKey<OrganizerProfile>(p => p.OrganizerId)
                    .OnDelete(DeleteBehavior.Cascade);
            });

            // Event and Badge are configured in separate configuration classes.
            modelBuilder.ApplyConfiguration(new EventConfiguration());
            modelBuilder.ApplyConfiguration(new BadgeConfiguration());
        }
    }
}
