
namespace GymManagementSystem.Models;

public class Session
{
    public int Id { get; set; }

    public string Description { get; set; } = null!;

    public int Capacity { get; set; }

    public DateTime StartDate { get; set; }

    public DateTime EndDate { get; set; }

    // Foreign Key
    public int TrainerId { get; set; }

    // Navigation Property
    public Trainer Trainer { get; set; } = null!;
}
