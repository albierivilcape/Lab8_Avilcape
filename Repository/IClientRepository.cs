using LAB8_Avilcapee.Models;
using LAB8_Avilcapee.Repository;

namespace Lab8_AVILCAPE.Repository.Interfaces;

public interface IClientRepository : IRepository<Client>
{
    Task<IEnumerable<Client>> GetByNameStartsWithAsync(string name);
    Task<object?> GetClientWithMostOrdersAsync();
    Task<IEnumerable<object>> GetProductsByClientIdAsync(int clientId);
    Task<IEnumerable<object>> GetClientsByProductIdAsync(int productId);
}