using System;
using System.Collections.Generic;
using System.Text;

namespace Matgary.Core.Entities
{
    public class CartItem : BaseEntity
    {
        public int ShoppingCartId { get; set; }

        public ShoppingCart ShoppingCart { get; set; } = null!;

        public int ProductId { get; set; }

        public Product Product { get; set; } = null!;

        public int Quantity { get; set; }
    }
}
