using EntityFramework__Assigment_2;
using EventHubApp.Data.Configurations;
using Microsoft.EntityFrameworkCore;

namespace EventHubApp.Data;

public class DbContextApp : DbContext
{
    public DbSet<Organizer> Organizers => Set<Organizer>();
    public DbSet<OrganizerProfile> OrganizerProfiles => Set<OrganizerProfile>();
    public DbSet<Event> Events => Set<Event>();
    public DbSet<Attendee> Attendees => Set<Attendee>();
    public DbSet<Badge> Badges => Set<Badge>();

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
            optionsBuilder.UseSqlServer(
                "Server=.;Database=EventHubApp;Trusted_Connection=True;TrustServerCertificate=True;");
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<OrganizerProfile>(entity =>
        {
            entity.HasKey(p => p.Id);

            entity.Property(p => p.Bio)
                .HasMaxLength(1000);

            entity.Property(p => p.WebsiteUrl)
                .HasMaxLength(300);

            entity.Property(p => p.LogoUrl)
                .HasMaxLength(300);

            entity.HasOne(p => p.Organizer)
                .WithOne(o => o.Profile)
                .HasForeignKey<OrganizerProfile>(p => p.OrganizerId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.ApplyConfiguration(new EventConfiguration());
        modelBuilder.ApplyConfiguration(new BadgeConfiguration());
    }
}