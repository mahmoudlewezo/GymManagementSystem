
using System.ComponentModel.DataAnnotations;

namespace GymManagementSystem.ViewModels.Sessions;

public class SessionCreateViewModel
{
    [Required]
    [StringLength(500)]
    public string Description { get; set; } = null!;

    [Range(1, 25)]
    public int Capacity { get; set; }

    [Required]
    public DateTime StartDate { get; set; }

    [Required]
    public DateTime EndDate { get; set; }

    [Range(1, int.MaxValue)]
    public int TrainerId { get; set; }
}

