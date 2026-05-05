using Lab8_AVILCAPE.Repository.Interfaces;
using LAB8_Avilcapee.Models;

public class OrderService : IOrderService
{
    private readonly IUnitOfWork _unitOfWork;

    public OrderService(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<IEnumerable<object>> GetProductsByOrder(int orderId)
    {
        return await _unitOfWork.Orders.GetProductsByOrderIdAsync(orderId);
    }
    public async Task<int> ObtenerTotalProductos(int orderId)
    {
        return await _unitOfWork.Orders.GetTotalQuantityByOrderIdAsync(orderId);
    }
    
    public async Task<IEnumerable<Order>> ObtenerDespuesDeFecha(DateTime date)
    {
        return await _unitOfWork.Orders.GetOrdersAfterDateAsync(date);
    }
    public async Task<IEnumerable<object>> ObtenerPedidosConDetalles()
    {
        return await _unitOfWork.Orders.GetAllOrdersWithDetailsAsync();
    }

}