namespace StoreAdmin.Repositories.Interfaces;

/// <summary>Базовый репозиторий с типовыми CRUD-операциями.</summary>
public interface IRepository<T> where T : class
{
    Task<T?> GetByIdAsync(int id);
    Task<IEnumerable<T>> GetAllAsync();
    Task AddAsync(T entity);
    void Update(T entity);
    void Delete(T entity);
    Task SaveAsync();
}
