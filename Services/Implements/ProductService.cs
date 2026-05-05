
using Lab8_AVILCAPE.Repository.Interfaces;
using LAB8_Avilcapee.Models;

public class ProductService : IProductService
{
    private readonly IUnitOfWork _unitOfWork;

    public ProductService(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<IEnumerable<Product>> ObtenerPorPrecio(decimal price)
    {
        return await _unitOfWork.Products.GetByPriceGreaterThanAsync(price);
    }
    
    public async Task<Product?> ObtenerMasCaro()
    {
        return await _unitOfWork.Products.GetMostExpensiveProductAsync();
    }
    public async Task<decimal> ObtenerPromedioPrecio()
    {
        return await _unitOfWork.Products.GetAveragePriceAsync();
    }
    public async Task<IEnumerable<Product>> ObtenerSinDescripcion()
    {
        return await _unitOfWork.Products.GetProductsWithoutDescriptionAsync();
    }
    
}