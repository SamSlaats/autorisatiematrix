using Autorisatiematrix.Domain;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Autorisatiematrix.Infrastructure;

internal sealed class AuditRegelConfiguratie : IEntityTypeConfiguration<AuditRegel>
{
    public void Configure(EntityTypeBuilder<AuditRegel> builder)
    {
        builder.ToTable("AuditRegels");
        builder.HasKey(a => a.Id);
        builder.Property(a => a.Id).ValueGeneratedOnAdd();
        builder.Property(a => a.SoortWijziging).HasConversion<string>().HasMaxLength(50);
        builder.Property(a => a.OnderwerpCategorie).HasConversion<string>().HasMaxLength(50);
        builder.Property(a => a.OnderwerpNaam).IsRequired().HasMaxLength(100);
        builder.Property(a => a.DoorNaam).IsRequired().HasMaxLength(100);
        builder.Property(a => a.Reden).IsRequired().HasMaxLength(256);
        builder.Property(a => a.Na).IsRequired();
        builder.Property(a => a.Tijdstip).IsRequired().HasConversion(tijdwijziging => tijdwijziging, tijdwijziging => DateTime.SpecifyKind(tijdwijziging, DateTimeKind.Utc));
        builder.Property(a => a.OnderwerpId).IsRequired();
        builder.Property(a => a.DoorId).IsRequired();
        builder.Property(a => a.Voor).IsRequired(false);
    }
}