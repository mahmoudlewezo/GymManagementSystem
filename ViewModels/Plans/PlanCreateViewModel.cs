
using System.ComponentModel.DataAnnotations;

namespace GymManagementSystem.ViewModels.Plans;

public class PlanCreateViewModel
{
    [Required]
    [StringLength(100, MinimumLength = 3)]
    public string Name { get; set; } = null!;

    [Required]
    [StringLength(500)]
    public string Description { get; set; } = null!;

    [Range(1, 365)]
    public int DurationDays { get; set; }

    [Range(typeof(decimal), "0.01", "9999999")]
    public decimal Price { get; set; }
}
