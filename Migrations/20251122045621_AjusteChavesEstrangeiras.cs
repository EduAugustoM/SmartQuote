using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace prova_web2.Migrations
{
    /// <inheritdoc />
    public partial class AjusteChavesEstrangeiras : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_ItensCotacao_Cotacoes_cotacaoId",
                table: "ItensCotacao");

            migrationBuilder.DropForeignKey(
                name: "FK_ItensCotacao_Produtos_produtoId",
                table: "ItensCotacao");

            migrationBuilder.DropForeignKey(
                name: "FK_PropostasItens_Fornecedores_fornecedorId",
                table: "PropostasItens");

            migrationBuilder.DropForeignKey(
                name: "FK_PropostasItens_ItensCotacao_itemCotacaoId",
                table: "PropostasItens");

            migrationBuilder.DropIndex(
                name: "IX_PropostasItens_fornecedorId",
                table: "PropostasItens");

            migrationBuilder.DropIndex(
                name: "IX_PropostasItens_itemCotacaoId",
                table: "PropostasItens");

            migrationBuilder.DropIndex(
                name: "IX_ItensCotacao_cotacaoId",
                table: "ItensCotacao");

            migrationBuilder.DropIndex(
                name: "IX_ItensCotacao_produtoId",
                table: "ItensCotacao");

            migrationBuilder.DropColumn(
                name: "fornecedorId",
                table: "PropostasItens");

            migrationBuilder.DropColumn(
                name: "itemCotacaoId",
                table: "PropostasItens");

            migrationBuilder.DropColumn(
                name: "cotacaoId",
                table: "ItensCotacao");

            migrationBuilder.DropColumn(
                name: "produtoId",
                table: "ItensCotacao");

            migrationBuilder.CreateIndex(
                name: "IX_PropostasItens_idFornecedor",
                table: "PropostasItens",
                column: "idFornecedor");

            migrationBuilder.CreateIndex(
                name: "IX_PropostasItens_idItemCotacao",
                table: "PropostasItens",
                column: "idItemCotacao");

            migrationBuilder.CreateIndex(
                name: "IX_ItensCotacao_idCotacao",
                table: "ItensCotacao",
                column: "idCotacao");

            migrationBuilder.CreateIndex(
                name: "IX_ItensCotacao_idProduto",
                table: "ItensCotacao",
                column: "idProduto");

            migrationBuilder.AddForeignKey(
                name: "FK_ItensCotacao_Cotacoes_idCotacao",
                table: "ItensCotacao",
                column: "idCotacao",
                principalTable: "Cotacoes",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_ItensCotacao_Produtos_idProduto",
                table: "ItensCotacao",
                column: "idProduto",
                principalTable: "Produtos",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_PropostasItens_Fornecedores_idFornecedor",
                table: "PropostasItens",
                column: "idFornecedor",
                principalTable: "Fornecedores",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_PropostasItens_ItensCotacao_idItemCotacao",
                table: "PropostasItens",
                column: "idItemCotacao",
                principalTable: "ItensCotacao",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_ItensCotacao_Cotacoes_idCotacao",
                table: "ItensCotacao");

            migrationBuilder.DropForeignKey(
                name: "FK_ItensCotacao_Produtos_idProduto",
                table: "ItensCotacao");

            migrationBuilder.DropForeignKey(
                name: "FK_PropostasItens_Fornecedores_idFornecedor",
                table: "PropostasItens");

            migrationBuilder.DropForeignKey(
                name: "FK_PropostasItens_ItensCotacao_idItemCotacao",
                table: "PropostasItens");

            migrationBuilder.DropIndex(
                name: "IX_PropostasItens_idFornecedor",
                table: "PropostasItens");

            migrationBuilder.DropIndex(
                name: "IX_PropostasItens_idItemCotacao",
                table: "PropostasItens");

            migrationBuilder.DropIndex(
                name: "IX_ItensCotacao_idCotacao",
                table: "ItensCotacao");

            migrationBuilder.DropIndex(
                name: "IX_ItensCotacao_idProduto",
                table: "ItensCotacao");

            migrationBuilder.AddColumn<int>(
                name: "fornecedorId",
                table: "PropostasItens",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "itemCotacaoId",
                table: "PropostasItens",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "cotacaoId",
                table: "ItensCotacao",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "produtoId",
                table: "ItensCotacao",
                type: "int",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_PropostasItens_fornecedorId",
                table: "PropostasItens",
                column: "fornecedorId");

            migrationBuilder.CreateIndex(
                name: "IX_PropostasItens_itemCotacaoId",
                table: "PropostasItens",
                column: "itemCotacaoId");

            migrationBuilder.CreateIndex(
                name: "IX_ItensCotacao_cotacaoId",
                table: "ItensCotacao",
                column: "cotacaoId");

            migrationBuilder.CreateIndex(
                name: "IX_ItensCotacao_produtoId",
                table: "ItensCotacao",
                column: "produtoId");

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
                name: "FK_PropostasItens_Fornecedores_fornecedorId",
                table: "PropostasItens",
                column: "fornecedorId",
                principalTable: "Fornecedores",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_PropostasItens_ItensCotacao_itemCotacaoId",
                table: "PropostasItens",
                column: "itemCotacaoId",
                principalTable: "ItensCotacao",
                principalColumn: "Id");
        }
    }
}
