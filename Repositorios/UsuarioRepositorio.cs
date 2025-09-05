using LojaApi.Data;
using LojaApi.Models;
using LojaApi.Repositorios.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace LojaApi.Repositorios
{
    public class UsuarioRepositorio : IUsuarioRepositorio
    {
        private readonly LojaApiDbContext _dbContext;

        public UsuarioRepositorio(LojaApiDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<UsuarioModel> Adicionar(UsuarioModel usuario)
        {
            await _dbContext.Usuarios.AddAsync(usuario);
            await _dbContext.SaveChangesAsync();

            return usuario;
        }

        public async Task<bool> Apagar(int id)
        {
            UsuarioModel usuarioPorId = await BuscarPorId(id);

            if (usuarioPorId == null)
            {
                throw new Exception("Usuario não encontrado");
            }

            _dbContext.Usuarios.Remove(usuarioPorId);
            await _dbContext.SaveChangesAsync();

            return true;
        }

        public async Task<UsuarioModel> Atualizar(UsuarioModel usuario, int id)
        {
            UsuarioModel usuarioPorId = await BuscarPorId(id);

            if (usuarioPorId == null)
            {
                throw new Exception($"Usuario do Id: {id} não encontrado.");
            }

            usuarioPorId.Id = usuario.Id;
            usuarioPorId.Nome = usuario.Nome;
            usuarioPorId.Email = usuario.Email;
            usuarioPorId.Senha = usuario.Senha;
            usuarioPorId.DataNascimento = usuario.DataNascimento;


            await _dbContext.SaveChangesAsync();

            return usuarioPorId;
        }

        public async Task<UsuarioModel> BuscarPorId(int id)
        {
            return await _dbContext.Usuarios
                .FirstOrDefaultAsync(x => x.Id == id);
        }

        public async Task<List<UsuarioModel>> BuscarTodosOsUsuaios()
        {
            return await _dbContext.Usuarios
               .ToListAsync();
        }

        public Task<List<UsuarioModel>> BuscarTodosOsUsuarios()
        {
            throw new NotImplementedException();
        }
    }
}
