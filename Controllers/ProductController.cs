using Lab8_AVILCAPE.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

[ApiController]
[Route("api/[controller]")]
public class ProductController : ControllerBase
{
    private readonly IProductService _service;

    public ProductController(IProductService service)
    {
        _service = service;
    }

    [HttpGet("precio-mayor")]
    public async Task<IActionResult> GetByPrice(decimal price)
    {
        var result = await _service.ObtenerPorPrecio(price);
        return Ok(result);
    }
    [HttpGet("mas-caro")]
    public async Task<IActionResult> GetMostExpensive()
    {
        var product = await _service.ObtenerMasCaro();
        return Ok(product);
    }
    [HttpGet("promedio-precio")]
    public async Task<IActionResult> GetAveragePrice()
    {
        var result = await _service.ObtenerPromedioPrecio();
        return Ok(result);
    }
    [HttpGet("sin-descripcion")]
    public async Task<IActionResult> GetWithoutDescription()
    {
        var result = await _service.ObtenerSinDescripcion();
        return Ok(result);
    }   
}