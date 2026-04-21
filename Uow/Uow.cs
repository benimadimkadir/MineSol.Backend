using Microsoft.EntityFrameworkCore;
using MineSol.Backend.Context;
using MineSol.Backend.Entities;
using MineSol.Backend.Repositories;

namespace MineSol.Backend.Uow
{
    public class Uow : IUow
    {
        private readonly MineSolContext _context;

        public Uow(MineSolContext context)
        {
            _context = context;
        }
        public IRepository<T> GetRepository<T>() where T : BaseEntity
        {
            return new Repository<T>(_context);
        }
        public async Task SaveChangesAsync()
        {
            await _context.SaveChangesAsync();
        }
        public async Task<int> ExecuteSqlInterpolatedAsync(FormattableString sql)
        {
            return await _context.Database.ExecuteSqlInterpolatedAsync(sql);
        }
    }
}
