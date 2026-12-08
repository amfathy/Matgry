using Matgary.Core.Entities;
using Matgary.Core.Specification;
using System;
using System.Collections.Generic;
using System.Text;

namespace Matgary.Core.Repositories
{
    public interface IGenericRepository <T> where T : BaseEntity
    {
        #region withoutSpecification 
         Task<IEnumerable<T>> GetAllAsync();
         Task <T> GetByIdAsync(int id);
        #endregion

     
        IQueryable<T> GetAllQuerable();
        
        #region withSpecification
        public Task<IEnumerable<T>> GetAllAsyncspec(ISpecification<T> spec);

        public Task <T> GetbyIdspec (ISpecification<T> spec);

        #endregion

    }

}
