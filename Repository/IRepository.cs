namespace LAB8_Avilcapee.Repository;
using System.Linq.Expressions;


public interface IRepository<T> where T : class
{
    Task<IEnumerable<T>> GetAllAsync();
    Task<T?> GetByIdAsync(int id);

    Task<IEnumerable<T>> FindAsync(Expression<Func<T, bool>> predicate);

    Task<IEnumerable<T>> GetAllWithIncludeAsync(params Expression<Func<T, object>>[] includes);

    Task InsertAsync(T entity);
    void Update(T entity);
    void Delete(T entity);
}