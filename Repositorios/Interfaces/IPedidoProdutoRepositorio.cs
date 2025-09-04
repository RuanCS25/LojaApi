using LojaApi.Models;

namespace LojaApi.Repositorios.Interfaces
{
    public interface IPedidoProdutoRepositorio
    {
        Task<List<PedidoProdutoModel>> BuscarTodosOsPedidosProdutos();
        Task<PedidoProdutoModel> BuscarPorId(int id);
        Task<PedidoProdutoModel> Adicionar(PedidoProdutoModel pedidoProduto);
        Task<PedidoProdutoModel> Atualizar(PedidoProdutoModel pedidoProduto, int id);
        Task<bool> Apagar(int id);
    }
}
