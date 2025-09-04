using LojaApi.Models;

namespace LojaApi.Repositorios.Interfaces
{
    public interface IPedidoRepositorio
    {
        Task<List<PedidoModel>> BuscarTodosOsPedidos();
        Task<PedidoModel> BuscarPorId(int id);
        Task<PedidoModel> Adicionar(PedidoModel pedido);
        Task<PedidoModel> Atualizar(PedidoModel pedido, int id);
        Task<bool> Apagar(int id);
    }
}
