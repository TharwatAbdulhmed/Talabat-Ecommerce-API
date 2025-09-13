using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Talabat_Core.Model;
using Talabat_Core.Repositories;
using Talabat_Repository.Data;

namespace Talabat_Repository
{
    public class UnitOfWork : IUnitOfWork
    {
        private readonly StoreContext _dbcontext;
        private Hashtable _repositories;

        public UnitOfWork(StoreContext context)
        {
            _dbcontext = context;
            _repositories = new Hashtable();
        }
        public async Task<int> CompletAsync()
         =>   await _dbcontext.SaveChangesAsync();
        

        public void Dispose()
        {
            _dbcontext.Dispose();
        }

        public IGenericRepository<TEntity> Repository<TEntity>() where TEntity : BaseEntity
        {
            var key = typeof(TEntity).Name;
            if(!_repositories.ContainsKey(key))
            {
                var repository = new GenericRepository<TEntity>(_dbcontext);
                _repositories.Add(key, repository);
            }
            return _repositories[key] as IGenericRepository<TEntity>;
        }
    }
}
