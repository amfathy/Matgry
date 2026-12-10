using Matgary.Core.Entities;
using System;
using System.Collections.Generic;
using System.Linq.Expressions;
using System.Text;

namespace Matgary.Core.Specification
{
    public class ProductWithTypeAndBrandSpecification : BaseSpecification <Product>
    {
        private void applyInclude()
        {
            Includes.Add(p => p.productBrand);
            Includes.Add(p => p.productType);
        }
        public ProductWithTypeAndBrandSpecification() : base ()
        {
            applyInclude();
        }

        public ProductWithTypeAndBrandSpecification(int id) : base(p => p.Id == id)
        {
            applyInclude();
        }

        public ProductWithTypeAndBrandSpecification(Expression<Func<Product , bool>> criteria) : base(criteria)
        {
            applyInclude();
        }
    }
}
