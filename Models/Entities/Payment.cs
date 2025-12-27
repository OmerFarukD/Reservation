using Models.Entities.Base;
using Models.Enums;

namespace Models.Entities;

public class Payment : BaseEntity
{
    public int ReservationId { get; set; }
    public string TransactionNumber { get; set; } = string.Empty;
    public decimal Amount { get; set; }
    public PaymentMethod PaymentMethod { get; set; }
    public PaymentStatus Status { get; set; } = PaymentStatus.Pending;
    public DateTime PaymentDate { get; set; }
    public string? Description { get; set; }
    public string? RefundReason { get; set; }
    public DateTime? RefundedAt { get; set; }

    // Navigation Properties
    public Reservation Reservation { get; set; } = null!;
}