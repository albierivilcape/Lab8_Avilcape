using LAB8_Avilcapee.Repository;

namespace Lab8_AVILCAPE.Repository.Interfaces;

public interface IUnitOfWork
{
    IClientRepository Clients { get; }
    IProductRepository Products { get; }
    IOrderRepository Orders { get; }
    
    IRepository<T> Repository<T>() where T : class;

    Task<int> Complete();
}