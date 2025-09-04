using LojaApi.Data;
using LojaApi.Models;
using LojaApi.Repositorios.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace LojaApi.Repositorios
{
    public class PedidoProdutoRepositorio : IPedidoProdutoRepositorio
    {
        private readonly LojaApiDbContext _dbContext;

        public PedidoProdutoRepositorio(LojaApiDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<PedidoProdutoModel> Adicionar(PedidoProdutoModel pedidoProduto)
        {
            await _dbContext.PedidoProdutos.AddAsync(pedidoProduto);
            await _dbContext.SaveChangesAsync();

            return pedidoProduto;
        }

        public async Task<bool> Apagar(int id)
        {
            PedidoProdutoModel pedidoProdutoPorId = await BuscarPorId(id);

            if (pedidoProdutoPorId == null)
            {
                throw new Exception("Pedido de Produto não encontrado");
            }

            _dbContext.PedidoProdutos.Remove(pedidoProdutoPorId);
            await _dbContext.SaveChangesAsync();

            return true;
        }

        public async Task<PedidoProdutoModel> Atualizar(PedidoProdutoModel pedidoProduto, int id)
        {
            PedidoProdutoModel pedidoProdutoPorId = await BuscarPorId(id);

            if (pedidoProdutoPorId == null)
            {
                throw new Exception($"Pedido produto do Id: {id} não encontrado.");
            }

            pedidoProdutoPorId.Id = pedidoProduto.Id;
            pedidoProdutoPorId.ProdutoId = pedidoProduto.ProdutoId;
            pedidoProdutoPorId.PedidoId = pedidoProduto.PedidoId;
            pedidoProdutoPorId.Quantidade = pedidoProduto.Quantidade;
            pedidoProdutoPorId.PrecoUnitario = pedidoProduto.PrecoUnitario;
            pedidoProdutoPorId.Produto = pedidoProduto.Produto;
            pedidoProdutoPorId.Pedido = pedidoProduto.Pedido;


            await _dbContext.SaveChangesAsync();

            return pedidoProdutoPorId;
        }

        public async Task<PedidoProdutoModel> BuscarPorId(int id)
        {
            return await _dbContext.PedidoProdutos
                .FirstOrDefaultAsync(x => x.Id == id);
        }

        public async Task<List<PedidoProdutoModel>> BuscarTodosOsPedidosProdutos()
        {
            return await _dbContext.PedidoProdutos
               .ToListAsync();
        }
    }
}
