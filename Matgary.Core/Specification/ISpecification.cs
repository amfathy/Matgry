using Matgary.Core.Entities;
using System;
using System.Collections.Generic;
using System.Linq.Expressions;
using System.Text;

namespace Matgary.Core.Specification
{
    public interface ISpecification <T> where T : BaseEntity
    {

        public Expression<Func<T , bool>> Criteria { get; set; }

        public List<Expression<Func<T , object>>> Includes { get; set; }
    }
}
