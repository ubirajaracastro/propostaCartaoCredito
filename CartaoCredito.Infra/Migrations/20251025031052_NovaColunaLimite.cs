using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CartaoCredito.Infra.Migrations
{
    /// <inheritdoc />
    public partial class NovaColunaLimite : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "Codigo",
                table: "Cartoes",
                newName: "CodigoSeguranca");

            migrationBuilder.AddColumn<decimal>(
                name: "Limite",
                table: "Cartoes",
                type: "decimal(18,2)",
                nullable: false,
                defaultValue: 0m);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Limite",
                table: "Cartoes");

            migrationBuilder.RenameColumn(
                name: "CodigoSeguranca",
                table: "Cartoes",
                newName: "Codigo");
        }
    }
}
