namespace GymMembershipManagementSystem.Api.Models;

public class MembershipPlan
{
    public int PlanId { get; set; }
    public string PlanName { get; set; } = string.Empty;
    public string PlanCode { get; set; } = string.Empty;
    public string BillingCycle { get; set; } = "Monthly";
    public int DurationDays { get; set; }
    public decimal Price { get; set; }
    public string Currency { get; set; } = "JOD";
    public string Description { get; set; } = string.Empty;
    public string Benefits { get; set; } = string.Empty;
    public string FacilitiesIncluded { get; set; } = string.Empty;
    public string TermsConditions { get; set; } = string.Empty;
    public bool IsAvailable { get; set; } = true;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public ICollection<Membership> Memberships { get; set; } = new List<Membership>();
}
