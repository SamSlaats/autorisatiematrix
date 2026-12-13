using Autorisatiematrix.Domain;
using Microsoft.EntityFrameworkCore;

namespace Autorisatiematrix.Infrastructure;

public sealed class AutorisatiematrixDbContext : DbContext
{
    public AutorisatiematrixDbContext(DbContextOptions<AutorisatiematrixDbContext> opties)
        : base(opties)
    {
    }

    public DbSet<Rol> Rollen => Set<Rol>();
    public DbSet<Medewerker> Medewerkers => Set<Medewerker>();
    public DbSet<AuditRegel> AuditRegels => Set<AuditRegel>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(AutorisatiematrixDbContext).Assembly);
    }
}