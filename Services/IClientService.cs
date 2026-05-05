

using LAB8_Avilcapee.Models;

namespace Lab8_AVILCAPE.Services.Interfaces;

public interface IClientService
{
    Task<IEnumerable<Client>> BuscarPorNombre(string nombre);
    Task<object?> ObtenerClienteConMasPedidos();
    Task<IEnumerable<object>> GetProductsByClientIdAsync(int clientId);
    Task<IEnumerable<object>> GetClientsByProductIdAsync(int productId);
}