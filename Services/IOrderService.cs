using LAB8_Avilcapee.Models;

public interface IOrderService
{
    Task<IEnumerable<object>> GetProductsByOrder(int orderId);
    Task<int> ObtenerTotalProductos(int orderId);
    Task<IEnumerable<Order>> ObtenerDespuesDeFecha(DateTime date);
    Task<IEnumerable<object>> ObtenerPedidosConDetalles();
}