using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace prova_web2.Migrations
{
    /// <inheritdoc />
    public partial class CorrigirDados : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_PropostasItens_CotacoesFornecedores_CotacaoFornecedorId",
                table: "PropostasItens");

            migrationBuilder.DropForeignKey(
                name: "FK_PropostasItens_ItensCotacao_ItemCotacaoId",
                table: "PropostasItens");

            migrationBuilder.DropTable(
                name: "CotacoesFornecedores");

            migrationBuilder.DropTable(
                name: "ItensCotacao");

            migrationBuilder.DropIndex(
                name: "IX_PropostasItens_CotacaoFornecedorId",
                table: "PropostasItens");

            migrationBuilder.DropIndex(
                name: "IX_PropostasItens_ItemCotacaoId",
                table: "PropostasItens");

            migrationBuilder.DropColumn(
                name: "CotacaoFornecedorId",
                table: "PropostasItens");

            migrationBuilder.DropColumn(
                name: "ItemCotacaoId",
                table: "PropostasItens");

            migrationBuilder.DropColumn(
                name: "idCotacaoFornecedor",
                table: "PropostasItens");

            migrationBuilder.RenameColumn(
                name: "quantidade",
                table: "PropostasItens",
                newName: "idFornecedor");

            migrationBuilder.RenameColumn(
                name: "precoUnitario",
                table: "PropostasItens",
                newName: "valor");

            migrationBuilder.RenameColumn(
                name: "idItemCotacao",
                table: "PropostasItens",
                newName: "idCotacao");

            migrationBuilder.AddColumn<int>(
                name: "cotacaoId",
                table: "PropostasItens",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "descricao",
                table: "PropostasItens",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<int>(
                name: "fornecedorId",
                table: "PropostasItens",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "descricao",
                table: "Cotacoes",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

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
                name: "IX_PropostasItens_cotacaoId",
                table: "PropostasItens",
                column: "cotacaoId");

            migrationBuilder.CreateIndex(
                name: "IX_PropostasItens_fornecedorId",
                table: "PropostasItens",
                column: "fornecedorId");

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

            migrationBuilder.AddForeignKey(
                name: "FK_PropostasItens_Cotacoes_cotacaoId",
                table: "PropostasItens",
                column: "cotacaoId",
                principalTable: "Cotacoes",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_PropostasItens_Fornecedores_fornecedorId",
                table: "PropostasItens",
                column: "fornecedorId",
                principalTable: "Fornecedores",
                principalColumn: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Cotacoes_Produtos_produtoId",
                table: "Cotacoes");

            migrationBuilder.DropForeignKey(
                name: "FK_PropostasItens_Cotacoes_cotacaoId",
                table: "PropostasItens");

            migrationBuilder.DropForeignKey(
                name: "FK_PropostasItens_Fornecedores_fornecedorId",
                table: "PropostasItens");

            migrationBuilder.DropIndex(
                name: "IX_PropostasItens_cotacaoId",
                table: "PropostasItens");

            migrationBuilder.DropIndex(
                name: "IX_PropostasItens_fornecedorId",
                table: "PropostasItens");

            migrationBuilder.DropIndex(
                name: "IX_Cotacoes_produtoId",
                table: "Cotacoes");

            migrationBuilder.DropColumn(
                name: "cotacaoId",
                table: "PropostasItens");

            migrationBuilder.DropColumn(
                name: "descricao",
                table: "PropostasItens");

            migrationBuilder.DropColumn(
                name: "fornecedorId",
                table: "PropostasItens");

            migrationBuilder.DropColumn(
                name: "descricao",
                table: "Cotacoes");

            migrationBuilder.DropColumn(
                name: "idProduto",
                table: "Cotacoes");

            migrationBuilder.DropColumn(
                name: "produtoId",
                table: "Cotacoes");

            migrationBuilder.RenameColumn(
                name: "valor",
                table: "PropostasItens",
                newName: "precoUnitario");

            migrationBuilder.RenameColumn(
                name: "idFornecedor",
                table: "PropostasItens",
                newName: "quantidade");

            migrationBuilder.RenameColumn(
                name: "idCotacao",
                table: "PropostasItens",
                newName: "idItemCotacao");

            migrationBuilder.AddColumn<int>(
                name: "CotacaoFornecedorId",
                table: "PropostasItens",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "ItemCotacaoId",
                table: "PropostasItens",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "idCotacaoFornecedor",
                table: "PropostasItens",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.CreateTable(
                name: "CotacoesFornecedores",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    idCotacao = table.Column<int>(type: "int", nullable: false),
                    idFornecedor = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CotacoesFornecedores", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "ItensCotacao",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    idCotacao = table.Column<int>(type: "int", nullable: false),
                    idProduto = table.Column<int>(type: "int", nullable: false),
                    quantidade = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ItensCotacao", x => x.Id);
                });

            migrationBuilder.CreateIndex(
                name: "IX_PropostasItens_CotacaoFornecedorId",
                table: "PropostasItens",
                column: "CotacaoFornecedorId");

            migrationBuilder.CreateIndex(
                name: "IX_PropostasItens_ItemCotacaoId",
                table: "PropostasItens",
                column: "ItemCotacaoId");

            migrationBuilder.AddForeignKey(
                name: "FK_PropostasItens_CotacoesFornecedores_CotacaoFornecedorId",
                table: "PropostasItens",
                column: "CotacaoFornecedorId",
                principalTable: "CotacoesFornecedores",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_PropostasItens_ItensCotacao_ItemCotacaoId",
                table: "PropostasItens",
                column: "ItemCotacaoId",
                principalTable: "ItensCotacao",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
