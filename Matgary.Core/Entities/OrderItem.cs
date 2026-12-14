namespace Matgary.Core.Entities;

public class OrderItem : BaseEntity
{
    public int OrderId { get; set; }
    public Order Order { get; set; } = null!;

    public int ProductId { get; set; }
    public Product Product { get; set; } = null!;

    public string ProductName { get; set; } = null!;
    public string PictureUrl { get; set; } = null!;

    public decimal Price { get; set; }

    public int Quantity { get; set; }
}