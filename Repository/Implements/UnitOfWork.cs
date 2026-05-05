using System.Collections;

using Lab8_AVILCAPE.Repository.Interfaces;
using LAB8_Avilcapee.Models;
using LAB8_Avilcapee.Repository;

namespace Lab8_AVILCAPE.Repository.Implements;

public class UnitOfWork : IUnitOfWork
{
    private readonly AppDbContext _context;
    private readonly Hashtable _repositories;

    public UnitOfWork(AppDbContext context)
    {
        _context = context;
        _repositories = new Hashtable();
    }
    public IClientRepository Clients => new ClientRepository(_context);
    public IProductRepository Products => new ProductRepository(_context);
    public IOrderRepository Orders => new OrderRepository(_context);
    
    
    public IRepository<T> Repository<T>() where T : class
    {
        var type = typeof(T).Name;

        if (_repositories.ContainsKey(type))
            return (IRepository<T>)_repositories[type];

        var repositoryInstance = new Repository<T>(_context);

        _repositories.Add(type, repositoryInstance);

        return repositoryInstance;
    }

    public async Task<int> Complete()
    {
        return await _context.SaveChangesAsync();
    }
}