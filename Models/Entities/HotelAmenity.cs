using Models.Entities.Base;

namespace Models.Entities;

public class HotelAmenity : BaseEntity
{
    public int HotelId { get; set; }
    public int AmenityId { get; set; }
    public bool IsFree { get; set; } = true;
    public decimal? Price { get; set; }

    // Navigation Properties
    public Hotel Hotel { get; set; } = null!;
    public Amenity Amenity { get; set; } = null!;
}