using LojaApi.Data;
using LojaApi.Models;
using LojaApi.Repositorios.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace LojaApi.Repositorios
{
    public class ProdutoRepositorio : IProdutoRepositorio
    {
        private readonly LojaApiDbContext _dbContext;

        public ProdutoRepositorio(LojaApiDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<ProdutoModel> Adicionar(ProdutoModel produto)
        {
            await _dbContext.Produtos.AddAsync(produto);
            await _dbContext.SaveChangesAsync();

            return produto;
        }

        public async Task<bool> Apagar(int id)
        {
            ProdutoModel produtoPorId = await BuscarPorId(id);

            if (produtoPorId == null)
            {
                throw new Exception("Produto não encontrado");
            }

            _dbContext.Produtos.Remove(produtoPorId);
            await _dbContext.SaveChangesAsync();

            return true;
        }

        public async Task<ProdutoModel> Atualizar(ProdutoModel produto, int id)
        {
            ProdutoModel produtoPorId = await BuscarPorId(id);

            if (produtoPorId == null)
            {
                throw new Exception($"Produto do Id: {id} não encontrado.");
            }

            produtoPorId.Id = produto.Id;
            produtoPorId.Nome = produto.Nome;
            produtoPorId.Descricao = produto.Descricao;
            produtoPorId.PrecoUnitario = produto.PrecoUnitario;


            await _dbContext.SaveChangesAsync();

            return produtoPorId;
        }

        public async Task<ProdutoModel> BuscarPorId(int id)
        {
            return await _dbContext.Produtos
                .FirstOrDefaultAsync(x => x.Id == id);
        }

        public async Task<List<ProdutoModel>> BuscarTodosOsProdutos()
        {
            return await _dbContext.Produtos
               .ToListAsync();
        }
    }
}
