using Matgary.Core.Entities.Entity;
using System;
using System.Collections.Generic;
using System.Text;

namespace Matgary.Core.Entities
{
    public class ShoppingCart : BaseEntity
    {
        public string UserId { get; set; } = null!;

        public ApplicationUser User { get; set; } = null!;

        public ICollection<CartItem> Items { get; set; }
            = new List<CartItem>();
    }
}
