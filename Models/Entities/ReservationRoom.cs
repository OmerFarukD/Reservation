using Models.Entities.Base;

namespace Models.Entities;

public class ReservationRoom : BaseEntity
{
    public int ReservationId { get; set; }
    public int RoomId { get; set; }
    public decimal PricePerNight { get; set; }
    public decimal TotalPrice { get; set; }

    // Navigation Properties
    public Reservation Reservation { get; set; } = null!;
    public Room Room { get; set; } = null!;
    public ICollection<RoomGuest> RoomGuests { get; set; } = new List<RoomGuest>();
}