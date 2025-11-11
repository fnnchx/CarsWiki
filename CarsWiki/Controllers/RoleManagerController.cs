using CarsWiki.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

[Authorize(Roles = "Admin")]
public class RoleManagerController : Controller
{
    private readonly UserManager<IdentityUser> _userManager;
    private readonly RoleManager<IdentityRole> _roleManager;

    public RoleManagerController(UserManager<IdentityUser> userManager, RoleManager<IdentityRole> roleManager)
    {
        _userManager = userManager;
        _roleManager = roleManager;
    }

    public async Task<IActionResult> Index()
    {
        var users = _userManager.Users.ToList();

        var userRolesViewModel = new List<UserRolesViewModel>();
        foreach (IdentityUser user in users)
        {
            var roles = await _userManager.GetRolesAsync(user);
            userRolesViewModel.Add(new UserRolesViewModel
            {
                UserId = user.Id,
                Email = user.Email,
                Roles = roles
            });
        }

        return View(userRolesViewModel);
    }

    public async Task<IActionResult> Assign(string userId)
    {
        var user = await _userManager.FindByIdAsync(userId);
        var roles = _roleManager.Roles.Select(r => r.Name).ToList();

        var model = new AssignRoleViewModel
        {
            UserId = user.Id,
            Email = user.Email,
            Roles = new SelectList(roles)
        };

        return View(model);
    }

    [HttpPost]
    public async Task<IActionResult> Assign(AssignRoleViewModel model)
    {
        var user = await _userManager.FindByIdAsync(model.UserId);

        if (!await _userManager.IsInRoleAsync(user, model.SelectedRole))
        {
            await _userManager.AddToRoleAsync(user, model.SelectedRole);
        }

        return RedirectToAction("Index");
    }
}