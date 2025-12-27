using Models.Entities.Base;

namespace Models.Entities;

public class SeasonalPrice : BaseEntity
{
    public int RoomTypeId { get; set; }
    public string SeasonName { get; set; } = string.Empty;
    public DateTime StartDate { get; set; }
    public DateTime EndDate { get; set; }
    public decimal Price { get; set; }
    public decimal? WeekendPrice { get; set; }

    // Navigation Properties
    public RoomType RoomType { get; set; } = null!;
}