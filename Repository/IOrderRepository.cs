

using LAB8_Avilcapee.Models;
using LAB8_Avilcapee.Repository;

namespace Lab8_AVILCAPE.Repository.Interfaces;

public interface IOrderRepository : IRepository<Order>
{
    Task<IEnumerable<object>> GetProductsByOrderIdAsync(int orderId);
    Task<int> GetTotalQuantityByOrderIdAsync(int orderId);
    Task<IEnumerable<Order>> GetOrdersAfterDateAsync(DateTime date);
    Task<IEnumerable<object>> GetAllOrdersWithDetailsAsync();
}