using Microsoft.AspNetCore.Mvc.Rendering;

public class AssignRoleViewModel
{
    public string UserId { get; set; }
    public string Email { get; set; }
    public SelectList Roles { get; set; }
    public string SelectedRole { get; set; }
}
