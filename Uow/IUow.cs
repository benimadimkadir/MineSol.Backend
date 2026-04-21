using MineSol.Backend.Entities;
using MineSol.Backend.Repositories;

namespace MineSol.Backend.Uow
{
    public interface IUow
    {
        IRepository<T> GetRepository<T>() where T : BaseEntity;
        Task SaveChangesAsync();
        Task<int> ExecuteSqlInterpolatedAsync(FormattableString sql);

    }
}
