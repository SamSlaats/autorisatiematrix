using Autorisatiematrix.Domain;
using Autorisatiematrix.Infrastructure;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Shouldly;

namespace Autorisatiematrix.IntegrationTests;

public class AuditRegelOpslagTests
{
    [Fact]
    public void AuditRegel_Verwijderen_WordtGeweigerd()
    {
        using var verbinding = new SqliteConnection("DataSource=:memory:");
        verbinding.Open();
        var opties = new DbContextOptionsBuilder<AutorisatiematrixDbContext>()
            .UseSqlite(verbinding)
            .Options;
        
        using (var context = new AutorisatiematrixDbContext(opties))
        {
            context.Database.Migrate();
            var tijdstip = new DateTime(2026, 11, 21, 19, 30, 0, DateTimeKind.Utc);
            var soortWijziging = SoortWijziging.RolAangemaakt;
            var onderwerpCategorie = OnderwerpSoort.Rol;
            var onderwerpId = Guid.NewGuid();
            var onderwerpNaam = "Planner";
            var doorId = Guid.NewGuid();
            var doorNaam = "Kevin Smit";
            string? voor = null;
            var na = "AUTH-TMS-Gebruiker, AUTH-TMS-Planner";
            var reden = "Test";
            context.AuditRegels.Add(new AuditRegel(tijdstip, soortWijziging, onderwerpCategorie, onderwerpId, onderwerpNaam, doorId, doorNaam, voor, na, reden));
            context.SaveChanges();
        }

        using var verwijdercontext = new AutorisatiematrixDbContext(opties);
        var opgehaaldeRegel = verwijdercontext.AuditRegels.Single();
        verwijdercontext.AuditRegels.Remove(opgehaaldeRegel);

        Should.Throw<DbUpdateException>(() => verwijdercontext.SaveChanges());

        using var telcontext = new AutorisatiematrixDbContext(opties);
        var regelsTellen = telcontext.AuditRegels.Count();
        var verwachteregels = 1;

        regelsTellen.ShouldBe(verwachteregels);
    }
}