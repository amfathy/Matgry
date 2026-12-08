using Matgary.Core.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace Matgary.Core.Repositories
{
    public interface IGenericRepository <T> where T : BaseEntity
    {
         Task <IEnumerable<T>> GetAllAsync();
         Task <T> GetByIdAsync(int id);

        IQueryable<T> GetAllQuerable();

    }
    
}
