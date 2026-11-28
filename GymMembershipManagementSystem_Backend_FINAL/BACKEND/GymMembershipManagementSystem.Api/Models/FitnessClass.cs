namespace GymMembershipManagementSystem.Api.Models;

public class FitnessClass
{
    public int ClassId { get; set; }
    public string ClassName { get; set; } = string.Empty;
    public string ClassType { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public int TrainerId { get; set; }
    public DateTime ClassDate { get; set; }
    public string StartTime { get; set; } = string.Empty;
    public string EndTime { get; set; } = string.Empty;
    public string StudioRoom { get; set; } = string.Empty;
    public int Capacity { get; set; }
    public bool IsActive { get; set; } = true;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public Trainer Trainer { get; set; } = null!;
    public ICollection<ClassBooking> Bookings { get; set; } = new List<ClassBooking>();
}
