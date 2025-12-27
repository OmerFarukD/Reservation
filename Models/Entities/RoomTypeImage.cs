using Models.Entities.Base;

namespace Models.Entities;

public class RoomTypeImage : BaseEntity
{
    public int RoomTypeId { get; set; }
    public string ImageUrl { get; set; } = string.Empty;
    public string? AltText { get; set; }
    public int DisplayOrder { get; set; }
    public bool IsPrimary { get; set; } = false;

    // Navigation Properties
    public RoomType RoomType { get; set; } = null!;
}