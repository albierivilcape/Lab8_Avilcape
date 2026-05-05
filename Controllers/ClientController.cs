using Lab8_AVILCAPE.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace Lab8_AVILCAPE.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ClientController : ControllerBase
{
    private readonly IClientService _service;

    public ClientController(IClientService service)
    {
        _service = service;
    }
    
    [HttpGet("buscar-por-nombre")]
    public async Task<IActionResult> BuscarPorNombre(string nombre)
    {
        var result = await _service.BuscarPorNombre(nombre);
        return Ok(result);
    } 
    
    [HttpGet("cliente-mas-pedidos")]
    public async Task<IActionResult> GetTopClient()
    {
        var result = await _service.ObtenerClienteConMasPedidos();
        return Ok(result);
    }
    [HttpGet("productos-por-cliente")]
    public async Task<IActionResult> GetProductsByClient(int clientId)
    {
        var result = await _service.GetProductsByClientIdAsync(clientId);
        return Ok(result);
    }
    [HttpGet("clientes-por-producto")]
    public async Task<IActionResult> GetClientsByProduct(int productId)
    {
        var result = await _service.GetClientsByProductIdAsync(productId);
        return Ok(result);
    }
}