using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Talabat_Core.Model;
using Talabat_Core.Specifications;

namespace Talabat_Core.Repositories
{
    public interface IGenericRepository<T> where T : BaseEntity
    {
        //this interface have two signature (getById/get all)for user
        Task<IReadOnlyList<T>> GetAllAsync();

        Task<T> GetByIdAsync(int id);  
        Task<IReadOnlyList<T>> GetAllSpecAsync(ISpecifications<T> spec);

        Task<T?> GetByIdSpecAsync(ISpecifications<T> spec);

        Task<int> GetCountWithSpecAsync(ISpecifications<T> spec); 

        Task AddAsync(T entity);
        void Update(T entity);
        void Delete(T entity);

    }
}
