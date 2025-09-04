using LojaApi.Data;
using LojaApi.Models;
using LojaApi.Repositorios.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace LojaApi.Repositorios
{
    public class PedidoRepositorio : IPedidoRepositorio
    {
        private readonly LojaApiDbContext _dbContext;

        public PedidoRepositorio(LojaApiDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<PedidoModel> Adicionar(PedidoModel pedido)
        {
            await _dbContext.Pedidos.AddAsync(pedido);
            await _dbContext.SaveChangesAsync();

            return pedido;
        }

        public async Task<bool> Apagar(int id)
        {
            PedidoModel pedidoPorId = await BuscarPorId(id);

            if (pedidoPorId == null)
            {
                throw new Exception("Pedido não encontrado");
            }

            _dbContext.Pedidos.Remove(pedidoPorId);
            await _dbContext.SaveChangesAsync();

            return true;
        }

        public async Task<PedidoModel> Atualizar(PedidoModel pedido, int id)
        {
            PedidoModel pedidoPorId = await BuscarPorId(id);

            if (pedidoPorId == null)
            {
                throw new Exception($"Pedido do Id: {id} não encontrado.");
            }

            pedidoPorId.Id = pedido.Id;
            pedidoPorId.UsuarioId = pedido.UsuarioId;
            pedidoPorId.EnderecoEntrega = pedido.EnderecoEntrega;
            pedidoPorId.Status = pedido.Status;
            pedidoPorId.MetodoPagamento = pedido.MetodoPagamento;
            pedidoPorId.Usuario = pedido.Usuario;


            await _dbContext.SaveChangesAsync();

            return pedidoPorId;
        }

        public async Task<PedidoModel> BuscarPorId(int id)
        {
            return await _dbContext.Pedidos
                .FirstOrDefaultAsync(x => x.Id == id);
        }

        public async Task<List<PedidoModel>> BuscarTodosOsPedidos()
        {
            return await _dbContext.Pedidos
               .ToListAsync();
        }
    }
}
