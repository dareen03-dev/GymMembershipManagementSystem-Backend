namespace GymMembershipManagementSystem.Api.Models;

public class ClassBooking
{
    public int BookingId { get; set; }
    public string BookingReference { get; set; } = string.Empty;
    public int ClassId { get; set; }
    public int MemberId { get; set; }
    public DateTime BookingDate { get; set; } = DateTime.UtcNow;
    public string Status { get; set; } = "Confirmed";
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public FitnessClass FitnessClass { get; set; } = null!;
    public Member Member { get; set; } = null!;
}
