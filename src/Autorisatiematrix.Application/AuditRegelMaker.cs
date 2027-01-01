using Autorisatiematrix.Domain;

namespace Autorisatiematrix.Application;

public sealed class AuditRegelMaker
{
    private readonly IHuidigeGebruiker _gebruiker;

    public AuditRegelMaker(IHuidigeGebruiker gebruiker)
    {
        _gebruiker = gebruiker;
    }

    public AuditRegel Maak(SoortWijziging soortWijziging, OnderwerpSoort onderwerpCategorie, Guid onderwerpId, string onderwerpNaam, string? voor, string na, string reden)
    {
        return new AuditRegel(DateTime.UtcNow, soortWijziging, onderwerpCategorie, onderwerpId, onderwerpNaam, _gebruiker.Id, _gebruiker.Naam, voor, na, reden);
    }
}