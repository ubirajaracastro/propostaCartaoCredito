using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace PropostaCredito.Infra.Migrations
{
    /// <inheritdoc />
    public partial class RemoveColumnLimite : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "LimiteAprovado",
                table: "PropostaCredito");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<decimal>(
                name: "LimiteAprovado",
                table: "PropostaCredito",
                type: "decimal(18,2)",
                nullable: false,
                defaultValue: 0m);
        }
    }
}
