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

    [Fact]
    public void AuditRegel_Bijwerken_WordtGeweigerd()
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

        using var updatecontext = new AutorisatiematrixDbContext(opties);
        Should.Throw<SqliteException>(() => updatecontext.AuditRegels.ExecuteUpdate(s => s.SetProperty(a => a.Reden, "Gewijzigd")));

        using var ophaalcontext = new AutorisatiematrixDbContext(opties);
        var opgehaaldeRegel = ophaalcontext.AuditRegels.Single();
        opgehaaldeRegel.Reden.ShouldBe("Test");
    }

    [Fact]
    public void AuditRegel_DirectVerwijderen_WordtGeweigerd()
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
        Should.Throw<SqliteException>(() => verwijdercontext.AuditRegels.ExecuteDelete());

        using var telcontext = new AutorisatiematrixDbContext(opties);
        var regelsTellen = telcontext.AuditRegels.Count();
        var verwachteregels = 1;

        regelsTellen.ShouldBe(verwachteregels);
    }

    [Fact]
    public void AuditRegel_DieNietAanDeControlesVoldoet_KanWordenTeruggelezen()
    {
        using var verbinding = new SqliteConnection("DataSource=:memory:");
        verbinding.Open();
        var opties = new DbContextOptionsBuilder<AutorisatiematrixDbContext>()
            .UseSqlite(verbinding)
            .Options;

        using (var context = new AutorisatiematrixDbContext(opties))
        {
            context.Database.Migrate();
            context.Database.ExecuteSqlRaw("""
            INSERT INTO AuditRegels
                (Tijdstip, SoortWijziging, OnderwerpCategorie, OnderwerpId, OnderwerpNaam,
                DoorId, DoorNaam, Voor, Na, Reden)
            VALUES
                ('2026-11-21 19:30:00', 'RolAangemaakt', 'Rol', '11111111-1111-1111-1111-111111111111', 'Planner',
                '22222222-2222-2222-2222-222222222222', 'Kevin Smit', NULL, 'AUTH-TMS-Gebruiker', '');
            """);

        }

        using var ophaalcontext = new AutorisatiematrixDbContext(opties);
        var opgehaaldeRegel = ophaalcontext.AuditRegels.Single();
        opgehaaldeRegel.Reden.ShouldBe("");

    }
}