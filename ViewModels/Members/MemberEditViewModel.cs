
namespace GymManagementSystem.ViewModels.Members;

public class MemberEditViewModel : MemberCreateViewModel
{
    public int Id { get; set; }

    public string? ExistingPhoto { get; set; }
}

