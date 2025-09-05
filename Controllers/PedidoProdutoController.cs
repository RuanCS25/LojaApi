using LojaApi.Models;
using LojaApi.Repositorios.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace LojaApi.Controllers
{
    [Authorize]
    [Route("api/[controller]")]
    [ApiController]
    public class PedidoProdutoController : ControllerBase
    {
        private readonly IPedidoProdutoRepositorio _pedidoProdutoRepositorio;

        public PedidoProdutoController(IPedidoProdutoRepositorio PedidoProdutoRepositorio)
        {
            _pedidoProdutoRepositorio = PedidoProdutoRepositorio;
        }

        [HttpGet]
        public async Task<ActionResult<List<PedidoProdutoModel>>> BuscarTodosPedidosProdutos()
        {
            List<PedidoProdutoModel> pedidos = await _pedidoProdutoRepositorio.BuscarTodosOsPedidosProdutos();
            return Ok(pedidos);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<PedidoProdutoModel>> BuscarPorId(int id)
        {
            PedidoProdutoModel pedidoProduto = await _pedidoProdutoRepositorio.BuscarPorId(id);
            return Ok(pedidoProduto);
        }

        [HttpPost]
        public async Task<ActionResult<PedidoProdutoModel>> Adicionar([FromBody] PedidoProdutoModel pedidoProdutoModel)
        {
            PedidoProdutoModel pedidoProduto = await _pedidoProdutoRepositorio.Adicionar(pedidoProdutoModel);
            return Ok(pedidoProduto);
        }

        [HttpPut("{id}")]
        public async Task<ActionResult<PedidoProdutoModel>> Atualizar(int id, [FromBody] PedidoProdutoModel pedidoProdutoModel)
        {
            pedidoProdutoModel.Id = id;
            PedidoProdutoModel pedidoProduto = await _pedidoProdutoRepositorio.Atualizar(pedidoProdutoModel, id);
            return Ok(pedidoProduto);
        }

        [HttpDelete("{id}")]
        public async Task<ActionResult<PedidoProdutoModel>> Apagar(int id)
        {
            bool apagado = await _pedidoProdutoRepositorio.Apagar(id);
            return Ok(apagado);
        }
    }
}
