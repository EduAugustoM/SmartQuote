using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace prova_web2.Migrations
{
    /// <inheritdoc />
    public partial class AjustePropostaItem : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "quantidade",
                table: "PropostasItens",
                type: "int",
                nullable: false,
                defaultValue: 0);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "quantidade",
                table: "PropostasItens");
        }
    }
}
