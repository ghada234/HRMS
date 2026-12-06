using DAL;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using System;
using System.Collections;
using System.Threading.Tasks;

namespace Repository
{
    public class UnitOfWorkRepository : IUnitOfWorkRepository
    {
        private readonly POSContext _POSContext;
        private Hashtable _repositories;

        public UnitOfWorkRepository()
        {

        }

        public UnitOfWorkRepository(POSContext POSContext)
        {
            _POSContext = POSContext;
        }
        public int Complete()
        {
            return _POSContext.SaveChanges();
        }

        public void Dispose()
        {
            _POSContext.Dispose();
        }

        public IGenericRepository<TEntity> Repository<TEntity>() where TEntity : class
        {

            //create new instance of hashtable if repositories==null
            if (_repositories == null)
            {
                _repositories = new Hashtable();
            }
            //if Tentity=productt so type=product

            var type = typeof(TEntity).Name;

            //create new instance of genericrepository<type> if inis't found in hashtable
            if (!_repositories.ContainsKey(type))
            {

                //repositorytype=Nam= genericrepository
                var repositoryType = typeof(GenericRepository<>);

                //var repositoryinstance=new Genericrepository<product>;


                var repositoryInstance = Activator.CreateInstance(repositoryType.MakeGenericType(typeof(TEntity), POSContext));
                
                _repositories.Add(type, repositoryInstance);
            }

            //convert object to type igenericrepository
            return (IGenericRepository<TEntity>)_repositories[type];

        }
    }
}
