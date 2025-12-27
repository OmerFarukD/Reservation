using Models.Entities.Base;

namespace Models.Entities;

public class Amenity : BaseEntity
{
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
    public string? IconUrl { get; set; }
    public bool IsHotelAmenity { get; set; }
    public bool IsRoomAmenity { get; set; }

    // Navigation Properties
    public ICollection<HotelAmenity> HotelAmenities { get; set; } = new List<HotelAmenity>();
    public ICollection<RoomTypeAmenity> RoomTypeAmenities { get; set; } = new List<RoomTypeAmenity>();
}