using ClienteApi.Model;
using ClienteApi.Repositories;
namespace ClienteApi.Services;
public class ClienteService
{
private readonly ClienteRepository _clienteRepository;
public ClienteService(ClienteRepository clienteRepository)
{
_clienteRepository = clienteRepository;
}
public async Task<List<Cliente>> ListarAsync()
{
return await _clienteRepository.ListarAsync();
}
}