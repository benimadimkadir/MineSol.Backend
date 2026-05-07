using Microsoft.EntityFrameworkCore;
using MineSol.Backend.Context;
using MineSol.Backend.Dtos;
using MineSol.Backend.Entities;
using System.Linq.Expressions;

namespace MineSol.Backend.Repositories
{
    public class Repository<T> : IRepository<T> where T : BaseEntity
    {
        private readonly MineSolContext _context;
        public Repository(MineSolContext context)
        {
            _context = context;
        }
        public async Task Create(T entity)
        {
            await _context.Set<T>().AddAsync(entity);
        }

        public async Task<List<T>> GetAll()
        {
            return await _context.Set<T>().AsNoTracking().ToListAsync();
        }

        public async Task<T?> GetByFilter(Expression<Func<T, bool>> filter, bool asNoTracking = false)
        {
            return asNoTracking ? await _context.Set<T>().SingleOrDefaultAsync(filter) : await _context.Set<T>().AsNoTracking().SingleOrDefaultAsync(filter);
        }

        public async Task<T?> Find(object id)
        {
            return await _context.Set<T>().FindAsync(id);
        }

        public IQueryable<T> GetQuery()
        {
            return _context.Set<T>().AsQueryable();
        }

        public void Remove(T entity)
        {
            _context.Set<T>().Remove(entity);
        }

        public void Update(T entity, T unchanged)
        {
            _context.Entry(unchanged).CurrentValues.SetValues(entity);
        }
        //public async Task<List<T>> GetAllByFilter(Expression<Func<T, bool>> filter)
        //{
        //    return await _context.Set<T>().Where(filter).AsNoTracking().ToListAsync();
        //}
        public async Task<List<T>> GetAllByFilter(Expression<Func<T, bool>> filter, bool asNoTracking = false)
        {
            IQueryable<T> query = _context.Set<T>().Where(filter);

            if (!asNoTracking)
            {
                query = query.AsNoTracking();
            }

            return await query.ToListAsync();
        }
        public async Task<PagedResult<T>> GetPaged(
int pageNumber,
int pageSize,
Expression<Func<T, bool>>? filter = null,
Func<IQueryable<T>, IOrderedQueryable<T>>? orderBy = null,
Func<IQueryable<T>, IQueryable<T>>? include = null,
bool asNoTracking = false)
        {
            if (pageNumber < 1)
                pageNumber = 1;

            if (pageSize < 1)
                pageSize = 10;

            IQueryable<T> query = _context.Set<T>();

            if (filter != null)
                query = query.Where(filter);

            int totalCount = await query.CountAsync();

            if (include != null)
                query = include(query);

            if (orderBy != null)
                query = orderBy(query);

            if (!asNoTracking)
                query = query.AsNoTracking();

            List<T> items = await query
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();

            return new PagedResult<T>
            {
                Items = items,
                PageNumber = pageNumber,
                PageSize = pageSize,
                TotalCount = totalCount
            };
        }
    }
}
