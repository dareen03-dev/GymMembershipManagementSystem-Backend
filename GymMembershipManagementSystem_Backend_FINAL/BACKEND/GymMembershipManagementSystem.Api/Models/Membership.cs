namespace GymMembershipManagementSystem.Api.Models;

public class Membership
{
    public int MembershipId { get; set; }
    public string ReferenceNumber { get; set; } = string.Empty;
    public int MemberId { get; set; }
    public int PlanId { get; set; }
    public DateTime StartDate { get; set; }
    public DateTime EndDate { get; set; }
    public decimal PricePaid { get; set; }
    public string Currency { get; set; } = "JOD";
    public string Status { get; set; } = "Active";
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;

    public Member Member { get; set; } = null!;
    public MembershipPlan Plan { get; set; } = null!;
}
