
namespace GymManagementSystem.ViewModels.Memberships;

public class MembershipDetailsViewModel
{
    public int Id { get; set; }

    public string MemberName { get; set; } = null!;

    public string PlanName { get; set; } = null!;

    public DateTime StartDate { get; set; }

    public DateTime EndDate { get; set; }

    public string Status { get; set; } = null!;
}

