using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace prova_web2.Migrations
{
    /// <inheritdoc />
    public partial class CorrigirDadosFinal : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_PropostasItens_Cotacoes_cotacaoId",
                table: "PropostasItens");

            migrationBuilder.DropColumn(
                name: "descricao",
                table: "PropostasItens");

            migrationBuilder.RenameColumn(
                name: "valor",
                table: "PropostasItens",
                newName: "PrecoUnitario");

            migrationBuilder.RenameColumn(
                name: "idCotacao",
                table: "PropostasItens",
                newName: "idItemCotacao");

            migrationBuilder.RenameColumn(
                name: "cotacaoId",
                table: "PropostasItens",
                newName: "itemCotacaoId");

            migrationBuilder.RenameIndex(
                name: "IX_PropostasItens_cotacaoId",
                table: "PropostasItens",
                newName: "IX_PropostasItens_itemCotacaoId");

            migrationBuilder.CreateTable(
                name: "ItemCotacao",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Quantidade = table.Column<int>(type: "int", nullable: false),
                    idCotacao = table.Column<int>(type: "int", nullable: false),
                    cotacaoId = table.Column<int>(type: "int", nullable: true),
                    idProduto = table.Column<int>(type: "int", nullable: false),
                    produtoId = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ItemCotacao", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ItemCotacao_Cotacoes_cotacaoId",
                        column: x => x.cotacaoId,
                        principalTable: "Cotacoes",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_ItemCotacao_Produtos_produtoId",
                        column: x => x.produtoId,
                        principalTable: "Produtos",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateIndex(
                name: "IX_ItemCotacao_cotacaoId",
                table: "ItemCotacao",
                column: "cotacaoId");

            migrationBuilder.CreateIndex(
                name: "IX_ItemCotacao_produtoId",
                table: "ItemCotacao",
                column: "produtoId");

            migrationBuilder.AddForeignKey(
                name: "FK_PropostasItens_ItemCotacao_itemCotacaoId",
                table: "PropostasItens",
                column: "itemCotacaoId",
                principalTable: "ItemCotacao",
                principalColumn: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_PropostasItens_ItemCotacao_itemCotacaoId",
                table: "PropostasItens");

            migrationBuilder.DropTable(
                name: "ItemCotacao");

            migrationBuilder.RenameColumn(
                name: "itemCotacaoId",
                table: "PropostasItens",
                newName: "cotacaoId");

            migrationBuilder.RenameColumn(
                name: "idItemCotacao",
                table: "PropostasItens",
                newName: "idCotacao");

            migrationBuilder.RenameColumn(
                name: "PrecoUnitario",
                table: "PropostasItens",
                newName: "valor");

            migrationBuilder.RenameIndex(
                name: "IX_PropostasItens_itemCotacaoId",
                table: "PropostasItens",
                newName: "IX_PropostasItens_cotacaoId");

            migrationBuilder.AddColumn<string>(
                name: "descricao",
                table: "PropostasItens",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddForeignKey(
                name: "FK_PropostasItens_Cotacoes_cotacaoId",
                table: "PropostasItens",
                column: "cotacaoId",
                principalTable: "Cotacoes",
                principalColumn: "Id");
        }
    }
}
