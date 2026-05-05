
using Lab8_AVILCAPE.Repository.Interfaces;
using Lab8_AVILCAPE.Services.Interfaces;
using LAB8_Avilcapee.Models;

namespace Lab8_AVILCAPE.Services.Implements;

public class ClientService : IClientService
{
    private readonly IUnitOfWork _unitOfWork;

    public ClientService(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<IEnumerable<Client>> BuscarPorNombre(string nombre)
    {
        return await _unitOfWork.Clients.GetByNameStartsWithAsync(nombre);
    }
    public async Task<object?> ObtenerClienteConMasPedidos()
    {
        return await _unitOfWork.Clients.GetClientWithMostOrdersAsync();
    }
    public async Task<IEnumerable<object>> GetProductsByClientIdAsync(int clientId)
    {
        return await _unitOfWork.Clients.GetProductsByClientIdAsync(clientId);
    }
    public async Task<IEnumerable<object>> GetClientsByProductIdAsync(int productId)
    {
        return await _unitOfWork.Clients.GetClientsByProductIdAsync(productId);
    }

}