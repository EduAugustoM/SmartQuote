using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace prova_web2.Migrations
{
    /// <inheritdoc />
    public partial class AjusteCotacao : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Cotacoes_Produtos_produtoId",
                table: "Cotacoes");

            migrationBuilder.DropIndex(
                name: "IX_Cotacoes_produtoId",
                table: "Cotacoes");

            migrationBuilder.DropColumn(
                name: "idProduto",
                table: "Cotacoes");

            migrationBuilder.DropColumn(
                name: "produtoId",
                table: "Cotacoes");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "idProduto",
                table: "Cotacoes",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "produtoId",
                table: "Cotacoes",
                type: "int",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_Cotacoes_produtoId",
                table: "Cotacoes",
                column: "produtoId");

            migrationBuilder.AddForeignKey(
                name: "FK_Cotacoes_Produtos_produtoId",
                table: "Cotacoes",
                column: "produtoId",
                principalTable: "Produtos",
                principalColumn: "Id");
        }
    }
}
