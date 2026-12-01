using MySqlConnector;
using IsaqueGit2A.Models;

namespace IsaqueGit2A.Repositories
{
    public class UsuarioRepository
    {
        private readonly string _connectionString;

        public UsuarioRepository(IConfiguration configuration)
        {
            _connectionString = configuration
                .GetConnectionString("DefaultConnection")
                ?? throw new InvalidOperationException(
                    "String de conexão não encontrada.");
        }

        public async Task CadastrarAsync(UsuarioModel usuario)
        {
            using var conexao = new MySqlConnection(_connectionString);

            await conexao.OpenAsync();

            string sql = @"INSERT INTO usuarios
                           (Nome, Email, SenhaHash)
                           VALUES (@Nome, @Email, @SenhaHash)";

            using var comando = new MySqlCommand(sql, conexao);

            comando.Parameters.AddWithValue("@Nome", usuario.Nome);
            comando.Parameters.AddWithValue("@Email", usuario.Email);
            comando.Parameters.AddWithValue("@SenhaHash", usuario.SenhaHash);

            await comando.ExecuteNonQueryAsync();
        }

        public async Task<UsuarioModel?> BuscarPorEmailAsync(string email)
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
