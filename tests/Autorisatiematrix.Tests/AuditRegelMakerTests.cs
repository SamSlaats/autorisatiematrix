using Autorisatiematrix.Application;
using Autorisatiematrix.Domain;
using Shouldly;

namespace Autorisatiematrix.Tests;

public class AuditRegelMakerTests
{
    [Fact]
    public void Maak_MetIngelogdeGebruiker_VultDoorEnTijdstip()
    {
        // Voorbereiden
        var gebruiker = new NepGebruiker();
        var maker = new AuditRegelMaker(gebruiker);
        var soortWijziging = SoortWijziging.RolAangemaakt;
        var onderwerpCategorie = OnderwerpSoort.Rol;
        var onderwerpId = Guid.NewGuid();
        var onderwerpNaam = "Planner";
        string? voor = null;
        var na = "AUTH-TMS-Gebruiker, AUTH-TMS-Planner";
        var reden = "Test";

        // Uitvoeren
        var regel = maker.Maak(soortWijziging, onderwerpCategorie, onderwerpId, onderwerpNaam, voor, na, reden);

        // Controleren
        regel.DoorId.ShouldBe(gebruiker.Id);
        regel.DoorNaam.ShouldBe(gebruiker.Naam);
        regel.Tijdstip.Kind.ShouldBe(DateTimeKind.Utc);
    }
}