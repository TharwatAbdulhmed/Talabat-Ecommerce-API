using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Talabat_Core.Model;
using Talabat_Core.Specifications;

namespace Talabat_Repository
{
    internal static class SpecificationsEvaluator<TEntity> where TEntity : BaseEntity
    {
        //make method to write query and take two parameter 1.dbSet , 2.specification
        public static IQueryable<TEntity> GetQuery(IQueryable<TEntity> inputQuery , ISpecifications<TEntity> spec)
        {
            var query = inputQuery; //dbContext.set<Order>

            //if criteria not = null add where
            if(spec.Criteria is not null)
            {
                query = query.Where(spec.Criteria);
            } //dbContext.set<TEntity>.where(P=>P.buyerEmail==?)

            if(spec.OrderBy is not null)
            {
                query = query.OrderBy(spec.OrderBy);
            }

            if(spec.OrderByDescending is not null)
            {
                query = query.OrderByDescending(spec.OrderByDescending);
            }

            //pagination using after filtration and sorting
            if(spec.IsPaginationEnabled)
                query = query.Skip(spec.Skip).Take(spec.Take);

            //add includes but need make aggregation operator
            query = spec.Includes.Aggregate(query, (CurrentValue, EndValue) =>
            
                CurrentValue.Include(EndValue)
            );
            ////dbContext.set<TEntity>.where(P=>P.Id==?)
            /////dbContext.set<TEntity>.where(P=>P.Id==?).Include(P=>P.TEntity)
            /////dbContext.set<TEntity>.where(P=>P.Id==?).Include(P=>P.TEntity).Include(P=>P.TEntity)
            return query;

        }
    }
}
