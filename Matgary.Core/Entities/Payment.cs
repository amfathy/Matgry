using Matgary.Core.Enums;

namespace Matgary.Core.Entities;

public class Payment : BaseEntity
{
    public int OrderId { get; set; }
    public Order Order { get; set; } = null!;

    public string PaymentIntentId { get; set; } = null!;

    public decimal Amount { get; set; }

    public PaymentStatus Status { get; set; }
}