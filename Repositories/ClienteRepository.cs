using ClienteApi.Data;
using ClienteApi.Model;
using Npgsql;

namespace ClienteApi.Repositories;

public class ClienteRepository
{
    private readonly ConexaoBanco _conexaoBanco;

    public ClienteRepository(ConexaoBanco conexaoBanco)
    {
        _conexaoBanco = conexaoBanco;
    }

    public async Task<List<Cliente>> ListarAsync()
    {
        List<Cliente> clientes = new();

        await using NpgsqlConnection conexao =
            await _conexaoBanco.CriarConexaoAsync();

        string sql = """
            SELECT id_cliente, nome, cpf, email, telefone, data_nascimento, ativo
            FROM cliente
            ORDER BY nome;
            """;

        await using NpgsqlCommand comando = new NpgsqlCommand(sql, conexao);

        await using NpgsqlDataReader leitor = await comando.ExecuteReaderAsync();

        int colunaId = leitor.GetOrdinal("id_cliente");
        int colunaNome = leitor.GetOrdinal("nome");
        int colunaCpf = leitor.GetOrdinal("cpf");
        int colunaEmail = leitor.GetOrdinal("email");
        int colunaTelefone = leitor.GetOrdinal("telefone");
        int colunaDataNascimento = leitor.GetOrdinal("data_nascimento");
        int colunaAtivo = leitor.GetOrdinal("ativo");

        while (await leitor.ReadAsync())
        {
            Cliente cliente = new Cliente(
                leitor.GetInt32(colunaId),
                leitor.GetString(colunaNome),
                leitor.GetString(colunaCpf),
                leitor.GetString(colunaEmail),
                leitor.IsDBNull(colunaTelefone)
                    ? null
                    : leitor.GetString(colunaTelefone),
                leitor.IsDBNull(colunaDataNascimento)
                    ? null
                    : leitor.GetDateTime(colunaDataNascimento),
                leitor.GetBoolean(colunaAtivo)
            );

            clientes.Add(cliente);
        }

        return clientes;
    }
}