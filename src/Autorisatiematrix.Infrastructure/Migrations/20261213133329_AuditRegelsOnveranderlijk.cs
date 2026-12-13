using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Autorisatiematrix.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AuditRegelsOnveranderlijk : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql("""
                CREATE TRIGGER AuditRegels_GeenVerwijderen
                BEFORE DELETE ON AuditRegels
                BEGIN
                    SELECT RAISE(ABORT, 'Auditregels kunnen niet worden verwijderd.');
                END;
                """);
            
            migrationBuilder.Sql("""
                CREATE TRIGGER AuditRegels_GeenWijzigen
                BEFORE UPDATE ON AuditRegels
                BEGIN
                    SELECT RAISE(ABORT, 'Auditregels kunnen niet worden gewijzigd.');
                END;
                """);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql("DROP TRIGGER AuditRegels_GeenVerwijderen");

            migrationBuilder.Sql("DROP TRIGGER AuditRegels_GeenWijzigen");
        }
    }
}
