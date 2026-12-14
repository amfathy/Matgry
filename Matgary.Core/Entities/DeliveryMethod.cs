namespace Matgary.Core.Entities;

public class DeliveryMethod : BaseEntity
{
    public string ShortName { get; set; } = null!;
    public string Description { get; set; } = null!;

    public decimal Cost { get; set; }

    public ICollection<Order> Orders { get; set; } = new List<Order>();
}