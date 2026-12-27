using Autorisatiematrix.Domain;
using Autorisatiematrix.Infrastructure;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Shouldly;

namespace Autorisatiematrix.IntegrationTests;

public class MedewerkerOpslagTests
{
    [Fact]
    public void Medewerker_MetRolEnUitzondering_HeeftNaTerugladenDezelfdeEffectieveRechten()
    {
        // Voorbereiden
        using var verbinding = new SqliteConnection("DataSource=:memory:");
        verbinding.Open();
        var opties = new DbContextOptionsBuilder<AutorisatiematrixDbContext>()
            .UseSqlite(verbinding)
            .Options;
        var vandaag = new DateOnly(2026, 11, 19);

        using (var context = new AutorisatiematrixDbContext(opties))
        {
            context.Database.Migrate();

            var planner = new Rol("Planner", new[] { new Recht("AUTH-TMS-Gebruiker"), new Recht("AUTH-TMS-Planner") });
            var lisa = new Medewerker("Lisa de Vries");
            lisa.WijsRolToe(planner);
            lisa.VoegUitzonderingToe(new Uitzondering(
                new Recht("AUTH-Boekhouding"),
                reden: "Helpt Financiën bij de jaarafsluiting",
                eigenaar: "Kevin Smit",
                vervaldatum: new DateOnly(2026, 12, 31)));

            context.Medewerkers.Add(lisa);
            context.SaveChanges();
        }

        // Uitvoeren
        using var nieuweContext = new AutorisatiematrixDbContext(opties);
        var terugladen = nieuweContext.Medewerkers
            .Include(m => m.Rollen)
            .Include(m => m.Uitzonderingen)
            .Single(m => m.Naam == "Lisa de Vries");
        
        // Controleren
        terugladen.EffectieveRechtenOp(vandaag).ShouldBe(
            new[] { new Recht("AUTH-TMS-Gebruiker"), new Recht("AUTH-TMS-Planner"), new Recht("AUTH-Boekhouding") },
            ignoreOrder: true);
    }
    
    [Fact]
    public void Medewerker_DieNietAanDeControlesVoldoet_KanWordenTeruggelezen()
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
            INSERT INTO Medewerkers
                (Id, Naam)
            VALUES
                ('33333333-3333-3333-3333-333333333333', '')
            """);
        }

        using var ophaalcontext = new AutorisatiematrixDbContext(opties);
        var opgehaaldeMedewerker = ophaalcontext.Medewerkers.Single();
        opgehaaldeMedewerker.Naam.ShouldBe("");

    }

    [Fact]
    public void Uitzondering_DieNietAanDeControlesVoldoet_KanWordenTeruggelezen()
    {
        using var verbinding = new SqliteConnection("DataSource=:memory:");
        verbinding.Open();
        var opties = new DbContextOptionsBuilder<AutorisatiematrixDbContext>()
            .UseSqlite(verbinding)
            .Options;

        using var context = (new AutorisatiematrixDbContext(opties));
        {
            context.Database.Migrate();
            context.Database.ExecuteSqlRaw("""
            INSERT INTO Medewerkers
                (Id, Naam)
            VALUES
                ('33333333-3333-3333-3333-333333333333', 'Lisa')
            """);
            context.Database.ExecuteSqlRaw("""
            INSERT INTO Uitzonderingen
                (Id, Reden, Eigenaar, Vervaldatum, MedewerkerId, Recht)
            VALUES
                ('44444444-4444-4444-4444-444444444444', '', 'Kevin Smit', '2026-12-31', '33333333-3333-3333-3333-333333333333', 'AUTH-Boekhouding')
            """);
        }
        
        using var ophaalcontext = new AutorisatiematrixDbContext(opties);
        var opgehaaldeMedewerker = ophaalcontext.Medewerkers
            .Include(m => m.Uitzonderingen)
            .Single();
        var opgehaaldeUitzondering = opgehaaldeMedewerker.Uitzonderingen.Single();
        opgehaaldeUitzondering.Reden.ShouldBe("");
    }
}