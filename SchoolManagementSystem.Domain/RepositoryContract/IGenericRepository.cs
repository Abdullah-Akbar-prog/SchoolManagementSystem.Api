using System.Linq.Expressions;

namespace SchoolManagementSystem.Domain.RepositoryContract
{
    public interface IGenericRepository<T> where T : class
    {
        void Add(T entity);
        void AddRange(IEnumerable<T> entity);
        void Update(T entity);
        void UpdateRange(IEnumerable<T> entity);
        void Remove(T entity);
        void RemoveRange(IEnumerable<T> entity);
        Task<T?> FindByIdAsync(int Id, CancellationToken cancellationToken = default);
        IQueryable<T> GetAllAsNoTracking();
        IQueryable<T> GetFiltered(Expression<Func<T, bool>> expression, bool asTracking);
        Task SaveChangeAsync(CancellationToken cancellationToken = default);
    }
}
