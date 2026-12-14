
using GymManagementSystem.Models;
using System.ComponentModel.DataAnnotations;

namespace GymManagementSystem.ViewModels.Trainers;

public class TrainerCreateViewModel
{
    [Required]
    [StringLength(50, MinimumLength = 3)]
    public string Name { get; set; } = null!;

    [Required]
    [EmailAddress]
    [StringLength(100)]
    public string Email { get; set; } = null!;

    [Required]
    [RegularExpression(@"^(010|011|012|015)[0-9]{8}$",
        ErrorMessage = "Enter a valid Egyptian phone number.")]
    public string Phone { get; set; } = null!;

    [Required]
    [DataType(DataType.Date)]
    public DateTime DateOfBirth { get; set; }

    [Required]
    public Gender Gender { get; set; }

    [Required]
    public string BuildingNumber { get; set; } = null!;

    [Required]
    public string Street { get; set; } = null!;

    [Required]
    public string City { get; set; } = null!;

    [Required]
    [StringLength(100)]
    public string Speciality { get; set; } = null!;
}

