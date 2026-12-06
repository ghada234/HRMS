using DAL;
using Microsoft.EntityFrameworkCore;
using System.Threading.Tasks;

namespace Repository
{
    public interface IUnitOfWorkRepository : IDisposable
    {
        IGenericRepository<TEntity> Repository<TEntity>() where TEntity : class;

        int Complete();
    }
}
