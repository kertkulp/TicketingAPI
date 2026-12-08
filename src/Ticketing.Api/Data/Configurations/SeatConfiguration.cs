using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

using Ticketing.Api.Domain;

namespace Ticketing.Api.Data.Configurations;

public class SeatConfiguration : IEntityTypeConfiguration<Seat>
{
    public void Configure(EntityTypeBuilder<Seat> builder)
    {
        builder.HasKey(s => s.Id);

        builder.Property(s => s.Row).IsRequired().HasMaxLength(10);
        builder.Property(s => s.Price).HasColumnType("numeric(10,2)");
        builder.Property(s => s.Status).HasConversion<string>().HasMaxLength(20);

        builder
            .HasIndex(s => new
            {
                s.EventId,
                s.Row,
                s.Number,
            })
            .IsUnique();
    }
}