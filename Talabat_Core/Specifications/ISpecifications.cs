using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;
using Talabat_Core.Model;

namespace Talabat_Core.Specifications
{
    public interface ISpecifications<T> where T : BaseEntity
    {
        //need make two signature 
        public Expression <Func<T,bool>> Criteria { get; set; } //Where(p=>p.Id==1)

        public List<Expression<Func<T,object>>> Includes { get; set; } //Include(P=.P.ProductCategory)

        public Expression<Func<T,object>> OrderBy { get; set; }
        public Expression <Func<T, object>> OrderByDescending { get; set; }

        public int Skip { get; set; }
        public int Take { get; set; }

        public bool IsPaginationEnabled { get; set; }
    }
}
