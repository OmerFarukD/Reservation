using Models.Entities.Base;
using Models.Identity;

namespace Models.Entities;

public class Guest : BaseEntity
{
    public int? UserId { get; set; }
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string PhoneNumber { get; set; } = string.Empty;
    public string? IdentityNumber { get; set; }
    public string? Nationality { get; set; }
    public DateTime? DateOfBirth { get; set; }
    public string? Address { get; set; }
    public string? City { get; set; }
    public string? Country { get; set; }
    public string? SpecialRequests { get; set; }

    // Navigation Properties
    public AppUser? User { get; set; }
    public ICollection<Reservation> Reservations { get; set; } = new List<Reservation>();
}