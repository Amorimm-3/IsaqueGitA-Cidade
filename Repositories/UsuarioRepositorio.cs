
using Microsoft.AspNetCore.Identity;
using MySqlConnector;
using IsaqueGit2A.Models;

namespace IsaqueGit2A.Repositories
{
    public class UsuarioRepositorio : IUsuarioRepositorio
    {
        private readonly string _connectionString;
        private readonly PasswordHasher<UsuarioModel> _passwordHasher;

        public UsuarioRepositorio(IConfiguration configuration)
        {
            _connectionString = configuration
                .GetConnectionString("DefaultConnection")
                ?? throw new InvalidOperationException(
                    "String de conexão não encontrada.");

            _passwordHasher = new PasswordHasher<UsuarioModel>();
        }

        public async Task<bool> Cadastrar(UsuarioModel usuario, string senha)
        {
            usuario.SenhaHash = _passwordHasher.HashPassword(usuario, senha);

            using var conexao = new MySqlConnection(_connectionString);

            await conexao.OpenAsync();

            string sql = @"INSERT INTO usuarios
                           (Nome, Email, SenhaHash)
                           VALUES (@Nome, @Email, @SenhaHash)";

            using var comando = new MySqlCommand(sql, conexao);

            comando.Parameters.AddWithValue("@Nome", usuario.Nome);
            comando.Parameters.AddWithValue("@Email", usuario.Email);
            comando.Parameters.AddWithValue("@SenhaHash", usuario.SenhaHash);

            int resultado = await comando.ExecuteNonQueryAsync();

            return resultado > 0;
        }

        public async Task<UsuarioModel?> BuscarEmail(string email)
        {
            using var conexao = new MySqlConnection(_connectionString);

            await conexao.OpenAsync();

            string sql = @"SELECT Id, Nome, Email, SenhaHash, DataCriacao
                           FROM usuarios
                           WHERE Email = @Email";

            using var comando = new MySqlCommand(sql, conexao);

            comando.Parameters.AddWithValue("@Email", email);

            using var leitor = await comando.ExecuteReaderAsync();

            if (await leitor.ReadAsync())
            {
                return new UsuarioModel
                {
                    Id = leitor.GetInt32("Id"),
                    Nome = leitor.GetString("Nome"),
                    Email = leitor.GetString("Email"),
                    SenhaHash = leitor.GetString("SenhaHash"),
                    DataCriacao = leitor.GetDateTime("DataCriacao")
                };
            }

            return null;
        }
    }
}
