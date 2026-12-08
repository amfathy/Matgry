using Matgary.Core.Entities;
using System;
using System.Collections.Generic;
using System.Linq.Expressions;
using System.Text;

namespace Matgary.Core.Specification
{
    public class ProductWithTypeAndBrandSpecification : BaseSpecification <Product>
    {
        public ProductWithTypeAndBrandSpecification() : base ()
        {
            Includes.Add( p => p.productBrand );
            Includes.Add( p => p.productType );
        }

        public ProductWithTypeAndBrandSpecification(int id) : base(p => p.Id == id)
        {
            Includes.Add(p => p.productBrand);
            Includes.Add(p => p.productType);
        }

        public ProductWithTypeAndBrandSpecification(Expression<Func<Product , bool>> criteria) : base(criteria)
        {
            Includes.Add(p => p.productBrand);
            Includes.Add(p => p.productType);
        }
    }
}
