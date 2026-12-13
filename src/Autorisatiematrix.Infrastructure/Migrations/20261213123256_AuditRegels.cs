using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Autorisatiematrix.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AuditRegels : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "AuditRegels",
                columns: table => new
                {
                    Id = table.Column<long>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    Tijdstip = table.Column<DateTime>(type: "TEXT", nullable: false),
                    SoortWijziging = table.Column<string>(type: "TEXT", maxLength: 50, nullable: false),
                    OnderwerpCategorie = table.Column<string>(type: "TEXT", maxLength: 50, nullable: false),
                    OnderwerpId = table.Column<Guid>(type: "TEXT", nullable: false),
                    OnderwerpNaam = table.Column<string>(type: "TEXT", maxLength: 100, nullable: false),
                    DoorId = table.Column<Guid>(type: "TEXT", nullable: false),
                    DoorNaam = table.Column<string>(type: "TEXT", maxLength: 100, nullable: false),
                    Voor = table.Column<string>(type: "TEXT", nullable: true),
                    Na = table.Column<string>(type: "TEXT", nullable: false),
                    Reden = table.Column<string>(type: "TEXT", maxLength: 256, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AuditRegels", x => x.Id);
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "AuditRegels");
        }
    }
}
