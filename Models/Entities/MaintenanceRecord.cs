using Models.Entities.Base;

namespace Models.Entities;

public class MaintenanceRecord : BaseEntity
{
    public int RoomId { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public DateTime StartDate { get; set; }
    public DateTime? EndDate { get; set; }
    public decimal? Cost { get; set; }
    public bool IsCompleted { get; set; } = false;
    public string? CompletedBy { get; set; }

    // Navigation Properties
    public Room Room { get; set; } = null!;
}