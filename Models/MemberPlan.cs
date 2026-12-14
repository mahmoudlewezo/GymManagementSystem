
namespace GymManagementSystem.Models;

public class MemberPlan
{
    public int Id { get; set; }

    public int MemberId { get; set; }

    public int PlanId { get; set; }

    public DateTime StartDate { get; set; }

    public DateTime EndDate { get; set; }

    // Navigation Properties
    public Member Member { get; set; } = null!;

    public Plan Plan { get; set; } = null!;

    // Computed Status
    public string Status =>
        EndDate > DateTime.Now ? "Active" : "Expired";
}

