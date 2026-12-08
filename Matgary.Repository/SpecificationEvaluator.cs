using Matgary.Core.Entities;
using Matgary.Core.Specification;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Query;
using System;
using System.Collections.Generic;
using System.Linq.Expressions;
using System.Text;

namespace Matgary.Repository
{
    public static class SpecificationEvaluator<T> where T : BaseEntity
    {
        public static IQueryable<T> GetQuery(IQueryable<T> input , ISpecification<T> baseSpecification)
        {
            var query = input;

            if (baseSpecification.Criteria != null) 
                query = query.Where(baseSpecification.Criteria);

            if (baseSpecification.Includes.Count > 0)
                query = baseSpecification.Includes.Aggregate(query, (CurrentQuery, IncludeQuery) => CurrentQuery.Include(IncludeQuery)); 

            return query; 

        }
    }
}
