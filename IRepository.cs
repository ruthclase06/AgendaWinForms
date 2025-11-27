using System.Collections.Generic;
using System.Threading.Tasks;

namespace AgendaWinForms
{
    public interface IRepository<T> where T : IEntity
    {
        Task<List<T>> GetAllAsync();
        Task<T> GetByIdAsync(int id);
        Task<int> AddAsync(T entity);
        Task UpdateAsync(T entity);
        Task DeleteAsync(int id);
        Task<List<T>> QueryAsync(System.Func<T, bool> predicate);
    }
}
