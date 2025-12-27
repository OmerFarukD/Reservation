using Models.Entities.Base;

namespace Models.Entities;

public class RoomTypeAmenity : BaseEntity
{
    public int RoomTypeId { get; set; }
    public int AmenityId { get; set; }

    // Navigation Properties
    public RoomType RoomType { get; set; } = null!;
    public Amenity Amenity { get; set; } = null!;
}