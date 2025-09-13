using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Talabat_Core.Model;
using Talabat_Core.Repositories;
using Talabat_Core.Specifications;
using Talabat_Repository.Data;

namespace Talabat_Repository
{

    public class GenericRepository<T> : IGenericRepository<T> where T : BaseEntity
    {
        private readonly StoreContext dbcontext;

        public GenericRepository(StoreContext dbcontext)
        {
            this.dbcontext = dbcontext;
        }

        public async Task AddAsync(T entity)
            => await dbcontext.AddAsync(entity);

        public void Delete(T entity)
        => dbcontext.Remove(entity);
        public void Update(T entity)
         => dbcontext.Update(entity);

        public async Task<IReadOnlyList<T>> GetAllAsync()
        {
            #region old Overload
            //if(typeof(T) ==  typeof(Product))
            //{
            //    return (IEnumerable<T>) await dbcontext.Products.Include(P=>P.Category)
            //                                                    .Include(P=>P.Brand)
            //                                                    .ToListAsync();

            //} 
            #endregion
            return await dbcontext.Set<T>().ToListAsync();
        }

        public async Task<IReadOnlyList<T>> GetAllSpecAsync(ISpecifications<T> spec)
        {
           return await AppleySpec(spec).ToListAsync();
        }

        public async Task<T> GetByIdAsync(int id)
        {

            #region OLd OverLoad
            //if(typeof(T) == typeof(Product) && id > 0)
            //{
            //    return dbcontext.Set<Product>().Where(p => p.Id == id).Include(P => P.Category)
            //                                                          .Include(p => p.Brand).FirstOrDefaultAsync() as T;
            //}

            #endregion
            return await dbcontext.Set<T>().FindAsync(id);



        }

        public async Task<T?> GetByIdSpecAsync(ISpecifications<T> spec)
        {
           return await AppleySpec(spec).FirstOrDefaultAsync();
        }

        public async Task<int> GetCountWithSpecAsync(ISpecifications<T> spec)
        {
            return await AppleySpec(spec).CountAsync();
        }


        private IQueryable<T> AppleySpec(ISpecifications<T> spec)
        {
            return  SpecificationsEvaluator<T>.GetQuery(dbcontext.Set<T>(), spec);
        }
        
         
    }
}
