using ClienteApi.Model;
using ClienteApi.Services;
using Microsoft.AspNetCore.Mvc;


namespace ClienteApi.Controllers;
[ApiController]
[Route("api/clientes")]
public class ClientesController : ControllerBase
{
    private readonly ClienteService _clienteService;
    public ClientesController(ClienteService clienteService)
    {
        _clienteService = clienteService;
    }

    [HttpGet]
    public async Task<ActionResult<List<Cliente>>> Listar()
    {
        List<Cliente> clientes = await _clienteService.ListarAsync();
        return Ok(clientes);
    }
}