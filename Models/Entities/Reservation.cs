using Models.Entities.Base;
using Models.Enums;

namespace Models.Entities;

public class Reservation : BaseEntity
{
    public string ReservationNumber { get; set; } = string.Empty;
    public int GuestId { get; set; }
    public int HotelId { get; set; }
    public DateTime CheckInDate { get; set; }
    public DateTime CheckOutDate { get; set; }
    public DateTime? ActualCheckIn { get; set; }
    public DateTime? ActualCheckOut { get; set; }
    public int AdultCount { get; set; }
    public int ChildCount { get; set; }
    public int TotalNights { get; set; }
    public decimal TotalAmount { get; set; }
    public decimal DiscountAmount { get; set; }
    public decimal FinalAmount { get; set; }
    public ReservationStatus Status { get; set; } = ReservationStatus.Pending;
    public string? SpecialRequests { get; set; }
    public string? CancellationReason { get; set; }
    public DateTime? CancelledAt { get; set; }

    // Navigation Properties
    public Guest Guest { get; set; } = null!;
    public Hotel Hotel { get; set; } = null!;
    public ICollection<ReservationRoom> ReservationRooms { get; set; } = new List<ReservationRoom>();
    public ICollection<Payment> Payments { get; set; } = new List<Payment>();
}