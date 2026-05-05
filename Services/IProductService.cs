

using LAB8_Avilcapee.Models;

public interface IProductService
{
    Task<IEnumerable<Product>> ObtenerPorPrecio(decimal price);
    Task<Product?> ObtenerMasCaro();
    Task<decimal> ObtenerPromedioPrecio();
    Task<IEnumerable<Product>> ObtenerSinDescripcion();

}