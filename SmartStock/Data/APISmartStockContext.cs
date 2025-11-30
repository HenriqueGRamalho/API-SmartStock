using Microsoft.EntityFrameworkCore;
using SmartStock.Models;

namespace SmartStock.Data
{
    public class DataContext : DbContext
    {

        public DataContext(DbContextOptions<DataContext> options) : base(options) { }

        public DbSet<Fornecedor> Fornecedores { get; set; }
        public DbSet<Pedido> Pedidos { get; set; }
        public DbSet<Produto> Produtos { get; set; }
        public DbSet<PedidoItem> PedidoItem { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);


            modelBuilder.Entity<Produto>(entity =>
            {
                entity.ToTable("Produtos");

                entity.HasKey(p => p.Id);

                entity.Property(p => p.Nome)
                    .IsRequired()
                    .HasMaxLength(150);

                entity.Property(p => p.Preco)
                    .HasColumnType("decimal(10,2)");
            });


            modelBuilder.Entity<Pedido>(entity =>
            {
                entity.ToTable("Pedidos");

                entity.HasKey(p => p.Id);

                entity.Property(p => p.Total)
                    .HasColumnType("decimal(10,2)");

                entity.Property(p => p.Status)
                    .IsRequired()
                    .HasMaxLength(50);

                entity.Property(p => p.Data)
                    .IsRequired();
            });


            modelBuilder.Entity<PedidoItem>(entity =>
            {
                entity.ToTable("PedidoItens");

                entity.HasKey(pi => pi.Id);

                entity.Property(pi => pi.PrecoUnitario)
                    .HasColumnType("decimal(10,2)");

                entity.Property(pi => pi.Quantidade)
                    .IsRequired();

                // Relacionamento: Pedido 1-N PedidoItem
                entity.HasOne(pi => pi.Pedido)
                    .WithMany(p => p.Itens)
                    .HasForeignKey(pi => pi.PedidoId)
                    .OnDelete(DeleteBehavior.Cascade);

                // Relacionamento: Produto 1-N PedidoItem
                entity.HasOne(pi => pi.Produto)
                    .WithMany(p => p.PedidoItens)
                    .HasForeignKey(pi => pi.ProdutoId)
                    .OnDelete(DeleteBehavior.Restrict);

                // Relacionamento: Fornecedo 1:N Produto
                modelBuilder.Entity<Produto>()
                    .HasOne(p => p.Fornecedor)
                    .WithMany(f => f.Produtos)
                    .HasForeignKey(p => p.FornecedorId);
            });
        }
    }
}

