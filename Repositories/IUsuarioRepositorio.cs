using IsaqueGit2A.Models;

namespace IsaqueGit2A.Repositories
{
    public interface IUsuarioRepositorio
    {
        Task<bool> Cadastrar(UsuarioModel usuario, string senha);

        Task<UsuarioModel?> BuscarEmail(string email);
    }
}