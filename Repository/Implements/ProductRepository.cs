
using Lab8_AVILCAPE.Repository.Interfaces;
using LAB8_Avilcapee.Models;
using Microsoft.EntityFrameworkCore;

namespace Lab8_AVILCAPE.Repository.Implements;

public class ProductRepository : Repository<Product>, IProductRepository
{
    private readonly AppDbContext _context;

    public ProductRepository(AppDbContext context) : base(context)
    {
        _context = context;
    }

    public async Task<IEnumerable<Product>> GetByPriceGreaterThanAsync(decimal price)
    {
        return await _context.Products
            .Where(p => p.Price > price)
            .ToListAsync();
    }
    public async Task<Product?> GetMostExpensiveProductAsync()
    {
        return await _context.Products
            .OrderByDescending(p => p.Price)
            .FirstOrDefaultAsync();
    }
    public async Task<decimal> GetAveragePriceAsync()
    {
        return await _context.Products.AverageAsync(p => p.Price);
    }
    public async Task<IEnumerable<Product>> GetProductsWithoutDescriptionAsync()
    {
        return await _context.Products
            .Where(p => string.IsNullOrEmpty(p.Description))
            .ToListAsync();
    }
    
}