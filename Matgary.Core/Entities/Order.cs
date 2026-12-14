using Matgary.Core.Entities.Entity;

namespace Matgary.Core.Entities;

public class Order : BaseEntity
{
    public string UserId { get; set; } = null!;

    public DateTime OrderDate { get; set; } = DateTime.UtcNow;

    public decimal SubTotal { get; set; }

    public int DeliveryMethodId { get; set; }
    public DeliveryMethod DeliveryMethod { get; set; } = null!;

    public OrderAddress ShippingAddress { get; set; } = null!;

    public ICollection<OrderItem> Items { get; set; } = new List<OrderItem>();
}