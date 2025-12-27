using Models.Entities.Base;

namespace Models.Entities;

public class RoomGuest : BaseEntity
{
    public int ReservationRoomId { get; set; }
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public string? IdentityNumber { get; set; }
    public DateTime? DateOfBirth { get; set; }
    public bool IsPrimaryGuest { get; set; } = false;

    // Navigation Properties
    public ReservationRoom ReservationRoom { get; set; } = null!;
}