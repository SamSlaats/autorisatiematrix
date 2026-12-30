using Autorisatiematrix.Application;

namespace Autorisatiematrix.Tests;

public sealed class NepGebruiker : IHuidigeGebruiker
{
    public Guid Id { get; } = new Guid("55555555-5555-5555-5555-555555555555");
    public string Naam { get; } = "Kevin Smit";
}