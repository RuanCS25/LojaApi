using LojaApi.Data;
using LojaApi.Models;
using LojaApi.Repositorios.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace LojaApi.Repositorios
{
    public class CategoriaRepositorio : ICategoriaRepositorio
    {
        private readonly LojaApiDbContext _dbContext;

        public CategoriaRepositorio(LojaApiDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<CategoriaModel> Adicionar(CategoriaModel categoria)
        {
            await _dbContext.Categorias.AddAsync(categoria);
            await _dbContext.SaveChangesAsync();

            return categoria;
        }

        public async Task<bool> Apagar(int id)
        {
            CategoriaModel categoriaPorId = await BuscarPorId(id);

            if (categoriaPorId == null)
            {
                throw new Exception("Categoria não encontrada");
            }

            _dbContext.Categorias.Remove(categoriaPorId);
            await _dbContext.SaveChangesAsync();

            return true;
        }

        public async Task<CategoriaModel> Atualizar(CategoriaModel categoria, int id)
        {
            CategoriaModel categoriaPorId = await BuscarPorId(id);

            if (categoriaPorId == null)
            {
                throw new Exception($"Categoria do Id: {id} não encontrada.");
            }

            categoriaPorId.Id = categoria.Id;
            categoriaPorId.Nome = categoria.Nome;
            categoriaPorId.Status = categoria.Status;

            await _dbContext.SaveChangesAsync();

            return categoriaPorId;
        }

        public async Task<CategoriaModel> BuscarPorId(int id)
        {
            return await _dbContext.Categorias
                .FirstOrDefaultAsync(x => x.Id == id);
        }

        public async Task<List<CategoriaModel>> BuscarTodasAsCategorias()
        {
            return await _dbContext.Categorias
               .ToListAsync();
        }
    }
}
