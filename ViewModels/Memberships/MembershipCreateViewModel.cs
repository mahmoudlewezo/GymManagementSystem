
using System.ComponentModel.DataAnnotations;

namespace GymManagementSystem.ViewModels.Memberships;

public class MembershipCreateViewModel
{
    [Range(1, int.MaxValue)]
    public int MemberId { get; set; }

    [Range(1, int.MaxValue)]
    public int PlanId { get; set; }
}

