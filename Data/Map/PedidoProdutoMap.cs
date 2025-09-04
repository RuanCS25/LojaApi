using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore;
using LojaApi.Models;

namespace LojaApi.Data.Map
{
    public class PedidoProdutoMap : IEntityTypeConfiguration<PedidoProdutoModel>
    {
        public void Configure(EntityTypeBuilder<PedidoProdutoModel> builder)
        {
            builder.Property(x => x.Id).ValueGeneratedOnAdd();
            builder.Property(x => x.ProdutoId).IsRequired();
            builder.Property(x => x.PedidoId).IsRequired();
            builder.Property(x => x.Quantidade).IsRequired();
            builder.Property(x => x.PrecoUnitario).IsRequired().HasMaxLength(255);
        }
    }
}