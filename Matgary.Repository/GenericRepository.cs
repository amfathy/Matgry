using Matgary.Core.Entities;
using Matgary.Core.Repositories;
using Matgary.Core.Specification;
using Matgary.Repository.Data;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace Matgary.Repository
{
    public class GenericRepository<T> : IGenericRepository<T> where T : BaseEntity
    {
        private  StoreContext _storeContext {  get; set; }
        public GenericRepository(StoreContext storeContext)
        {
            _storeContext = storeContext;
        }   
        public async Task<IEnumerable<T>> GetAllAsync()
        {
            // i need to handle case if get is product i need to choose include as eager loading beacuse of the relations 
            if(typeof(T) == typeof(Product)) 
                return (IEnumerable<T>) await _storeContext.Products.Include(p => p.productBrand).Include( p=> p.productType).ToListAsync(); 

            else  return await _storeContext.Set<T>().ToListAsync(); 
        }

        public async Task<T> GetByIdAsync(int id)
        {
            return await _storeContext.Set<T>().FirstOrDefaultAsync(x => x.Id == id);
        }
    

        IQueryable<T> IGenericRepository<T>.GetAllQuerable()
        {
            return _storeContext.Set<T>(); 
        }

        public async Task<IEnumerable<T>> GetAllAsyncspec(ISpecification<T> spec)
        {
            return await SpecificationEvaluator<T>.GetQuery(_storeContext.Set<T>() , spec).ToListAsync();      
        }

        public async Task<T> GetbyIdspec(ISpecification<T> spec)
        {
            return await SpecificationEvaluator<T>.GetQuery(_storeContext.Set<T>(), spec).FirstOrDefaultAsync();
        }


    }
}
