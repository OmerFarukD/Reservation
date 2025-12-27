using Models.Entities.Base;

namespace Models.Entities;

public class HotelImage : BaseEntity
{
    public int HotelId { get; set; }
    public string ImageUrl { get; set; } = string.Empty;
    public string? AltText { get; set; }
    public int DisplayOrder { get; set; }
    public bool IsPrimary { get; set; } = false;

    // Navigation Properties
    public Hotel Hotel { get; set; } = null!;
}