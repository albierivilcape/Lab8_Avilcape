using LAB8_Avilcapee.Models;
using LAB8_Avilcapee.Repository;

namespace Lab8_AVILCAPE.Repository.Interfaces;

public interface IProductRepository : IRepository<Product>
{
    Task<IEnumerable<Product>> GetByPriceGreaterThanAsync(decimal price);
    Task<Product?> GetMostExpensiveProductAsync();
    Task<decimal> GetAveragePriceAsync();
    Task<IEnumerable<Product>> GetProductsWithoutDescriptionAsync();
}