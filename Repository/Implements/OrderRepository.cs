
using Lab8_AVILCAPE.Repository.Interfaces;
using LAB8_Avilcapee.Models;
using Microsoft.EntityFrameworkCore;

namespace Lab8_AVILCAPE.Repository.Implements;

public class OrderRepository : Repository<Order>, IOrderRepository
{
    private readonly AppDbContext _context;

    public OrderRepository(AppDbContext context) : base(context)
    {
        _context = context;
    }

    public async Task<IEnumerable<object>> GetProductsByOrderIdAsync(int orderId)
    {
        return await _context.OrderDetails
            .Where(od => od.OrderId == orderId)
            .Select(od => new 
            {
                od.Product.Name,
                od.Quantity
            })
            .ToListAsync();
    }
    public async Task<int> GetTotalQuantityByOrderIdAsync(int orderId)
    {
        return await _context.OrderDetails
            .Where(od => od.OrderId == orderId)
            .Select(od => od.Quantity)
            .SumAsync();
    }
    public async Task<IEnumerable<Order>> GetOrdersAfterDateAsync(DateTime date)
    {
        return await _context.Orders
            .Where(o => o.OrderDate > date)
            .ToListAsync();
        
    }
    public async Task<IEnumerable<object>> GetAllOrdersWithDetailsAsync()
    {
        return await _context.OrderDetails
            .Select(od => new
            {
                od.OrderId,
                ProductName = od.Product.Name,
                od.Quantity
            })
            .ToListAsync();
    }
}