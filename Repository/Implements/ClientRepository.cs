
using Lab8_AVILCAPE.Repository.Interfaces;
using LAB8_Avilcapee.Models;
using Microsoft.EntityFrameworkCore;

namespace Lab8_AVILCAPE.Repository.Implements;

public class ClientRepository : Repository<Client>, IClientRepository
{
    private readonly AppDbContext _context;

    public ClientRepository(AppDbContext context) : base(context)
    {
        _context = context;
    }

   public async Task<IEnumerable<Client>> GetByNameStartsWithAsync(string name)
    {
        return await _context.Clients
            .Where(c => c.Name.StartsWith(name))
            .ToListAsync();
    }
    public async Task<object?> GetClientWithMostOrdersAsync()
    {
        return await _context.Orders
            .GroupBy(o => o.ClientId)
            .Select(g => new
            {
                ClientId = g.Key,
                TotalOrders = g.Count()
            })
            .OrderByDescending(g => g.TotalOrders)
            .FirstOrDefaultAsync();
    }
    public async Task<IEnumerable<object>> GetProductsByClientIdAsync(int clientId)
    {
        return await _context.Orders
            .Where(o => o.ClientId == clientId)
            .SelectMany(o => o.OrderDetails)
            .Select(od => new
            {
                ProductName = od.Product.Name
            })
            .ToListAsync();
    }
    public async Task<IEnumerable<object>> GetClientsByProductIdAsync(int productId)
    {
        return await _context.OrderDetails
            .Where(od => od.ProductId == productId)
            .Select(od => new
            {
                ClientName = od.Order.Client.Name
            })
            .Distinct()
            .ToListAsync();
    }
}