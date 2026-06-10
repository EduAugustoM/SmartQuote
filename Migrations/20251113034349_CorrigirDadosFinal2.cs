using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace prova_web2.Migrations
{
    /// <inheritdoc />
    public partial class CorrigirDadosFinal2 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_ItemCotacao_Cotacoes_cotacaoId",
                table: "ItemCotacao");

            migrationBuilder.DropForeignKey(
                name: "FK_ItemCotacao_Produtos_produtoId",
                table: "ItemCotacao");

            migrationBuilder.DropForeignKey(
                name: "FK_PropostasItens_ItemCotacao_itemCotacaoId",
                table: "PropostasItens");

            migrationBuilder.DropPrimaryKey(
                name: "PK_ItemCotacao",
                table: "ItemCotacao");

            migrationBuilder.RenameTable(
                name: "ItemCotacao",
                newName: "ItensCotacao");

            migrationBuilder.RenameIndex(
                name: "IX_ItemCotacao_produtoId",
                table: "ItensCotacao",
                newName: "IX_ItensCotacao_produtoId");

            migrationBuilder.RenameIndex(
                name: "IX_ItemCotacao_cotacaoId",
                table: "ItensCotacao",
                newName: "IX_ItensCotacao_cotacaoId");

            migrationBuilder.AddPrimaryKey(
                name: "PK_ItensCotacao",
                table: "ItensCotacao",
                column: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_ItensCotacao_Cotacoes_cotacaoId",
                table: "ItensCotacao",
                column: "cotacaoId",
                principalTable: "Cotacoes",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_ItensCotacao_Produtos_produtoId",
                table: "ItensCotacao",
                column: "produtoId",
                principalTable: "Produtos",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_PropostasItens_ItensCotacao_itemCotacaoId",
                table: "PropostasItens",
                column: "itemCotacaoId",
                principalTable: "ItensCotacao",
                principalColumn: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_ItensCotacao_Cotacoes_cotacaoId",
                table: "ItensCotacao");

            migrationBuilder.DropForeignKey(
                name: "FK_ItensCotacao_Produtos_produtoId",
                table: "ItensCotacao");

            migrationBuilder.DropForeignKey(
                name: "FK_PropostasItens_ItensCotacao_itemCotacaoId",
                table: "PropostasItens");

            migrationBuilder.DropPrimaryKey(
                name: "PK_ItensCotacao",
                table: "ItensCotacao");

            migrationBuilder.RenameTable(
                name: "ItensCotacao",
                newName: "ItemCotacao");

            migrationBuilder.RenameIndex(
                name: "IX_ItensCotacao_produtoId",
                table: "ItemCotacao",
                newName: "IX_ItemCotacao_produtoId");

            migrationBuilder.RenameIndex(
                name: "IX_ItensCotacao_cotacaoId",
                table: "ItemCotacao",
                newName: "IX_ItemCotacao_cotacaoId");

            migrationBuilder.AddPrimaryKey(
                name: "PK_ItemCotacao",
                table: "ItemCotacao",
                column: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_ItemCotacao_Cotacoes_cotacaoId",
                table: "ItemCotacao",
                column: "cotacaoId",
                principalTable: "Cotacoes",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_ItemCotacao_Produtos_produtoId",
                table: "ItemCotacao",
                column: "produtoId",
                principalTable: "Produtos",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_PropostasItens_ItemCotacao_itemCotacaoId",
                table: "PropostasItens",
                column: "itemCotacaoId",
                principalTable: "ItemCotacao",
                principalColumn: "Id");
        }
    }
}
