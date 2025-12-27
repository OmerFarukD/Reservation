using Models.Entities.Base;

namespace Models.Entities;

public class RoomType : BaseEntity
{
    public int HotelId { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public decimal BasePrice { get; set; }
    public int Capacity { get; set; }
    public int BedCount { get; set; }
    public string BedType { get; set; } = string.Empty;
    public int SizeSquareMeters { get; set; }
    public bool HasBalcony { get; set; }
    public bool HasSeaView { get; set; }
    public bool IsActive { get; set; } = true;

    // Navigation Properties
    public Hotel Hotel { get; set; } = null!;
    public ICollection<Room> Rooms { get; set; } = new List<Room>();
    public ICollection<RoomTypeImage> Images { get; set; } = new List<RoomTypeImage>();
    public ICollection<SeasonalPrice> SeasonalPrices { get; set; } = new List<SeasonalPrice>();
    public ICollection<RoomTypeAmenity> RoomTypeAmenities { get; set; } = new List<RoomTypeAmenity>();
}