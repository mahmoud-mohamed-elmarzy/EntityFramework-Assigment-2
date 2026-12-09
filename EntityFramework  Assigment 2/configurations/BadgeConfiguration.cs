using EntityFramework__Assigment_2;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace EventHubApp.Data.Configurations;

public class BadgeConfiguration : IEntityTypeConfiguration<Badge>
{
    public void Configure(EntityTypeBuilder<Badge> builder)
    {
        builder.HasKey(b => b.Id);

        builder.Property(b => b.BadgeNumber)
            .IsRequired()
            .HasMaxLength(50);

        builder.HasIndex(b => new { b.AttendeeId, b.BadgeNumber })
            .IsUnique();

        builder.Property(b => b.IssuedDate)
            .IsRequired();

        builder.Property(b => b.Tier)
            .HasConversion<string>()
            .HasMaxLength(20)
            .IsRequired();

        builder.HasOne(b => b.Attendee)
            .WithOne(a => a.Badge)
            .HasForeignKey<Badge>(b => b.AttendeeId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}