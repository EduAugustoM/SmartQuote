using Microsoft.EntityFrameworkCore;
using Models.Entidades;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {
    }

    public DbSet<Administrador> Administradores { get; set; }
    public DbSet<Fornecedor> Fornecedores { get; set; }
    public DbSet<Produto> Produtos { get; set; }
    public DbSet<Cotacao> Cotacoes { get; set; }
    public DbSet<PropostaItem> PropostasItens { get; set; }
    public DbSet<ItemCotacao> ItensCotacao { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        modelBuilder.Entity<PropostaItem>()
            .Property(p => p.PrecoUnitario)
            .HasColumnType("decimal(18,2)");
    }
}