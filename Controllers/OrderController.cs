using Lab8_AVILCAPE.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

[ApiController]
[Route("api/[controller]")]
public class OrderController : ControllerBase
{
    private readonly IOrderService _service;

    public OrderController(IOrderService service)
    {
        _service = service;
    }

    [HttpGet("productos-por-orden")]
    public async Task<IActionResult> GetProductsByOrder(int orderId)
    {
        var result = await _service.GetProductsByOrder(orderId);
        return Ok(result);
    }
    
    [HttpGet("total-productos")]
    public async Task<IActionResult> GetTotal(int orderId)
    {
        var total = await _service.ObtenerTotalProductos(orderId);
        return Ok(total);
    }
    
    [HttpGet("despues-de-fecha")]
    public async Task<IActionResult> GetAfterDate(DateTime date)
    {
        var result = await _service.ObtenerDespuesDeFecha(date);
        return Ok(result);
    }
    [HttpGet("pedidos-detalles")]
    public async Task<IActionResult> GetOrdersWithDetails()
    {
        var result = await _service.ObtenerPedidosConDetalles();
        return Ok(result);
    }
}   