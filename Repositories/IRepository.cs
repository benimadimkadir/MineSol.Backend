using MineSol.Backend.Dtos;
using MineSol.Backend.Entities;
using System.Linq.Expressions;

namespace MineSol.Backend.Repositories
{
    public interface IRepository<T> where T : BaseEntity
    {
        Task<List<T>> GetAll();
        Task<T> Find(object id);

        Task<T> GetByFilter(Expression<Func<T, bool>> filter, bool asNoTracking = false);

        Task Create(T entity);

        void Update(T entity, T unchanged);

        void Remove(T entity);

        IQueryable<T> GetQuery();
        //Task<List<T>> GetAllByFilter(Expression<Func<T, bool>> filter);
        Task<List<T>> GetAllByFilter(Expression<Func<T, bool>> filter, bool asNoTracking = false);
        Task<PagedResult<T>> GetPaged(
            int pageNumber,
            int pageSize,
            Expression<Func<T, bool>>? filter = null,
            Func<IQueryable<T>, IOrderedQueryable<T>>? orderBy = null,
            Func<IQueryable<T>, IQueryable<T>>? include = null,
            bool asNoTracking = false);
    }
}
