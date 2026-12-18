using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PrimeVideo.Data;
using PrimeVideo.ViewModels;

namespace PrimeVideo.Controllers;

/// <summary>
/// Asignación controlada de roles: solo Administrador puede asignar Administrador/Consulta.
/// </summary>
[Authorize(Roles = DbInitializer.AdminRole)]
public sealed class AdminController : Controller
{
    private readonly UserManager<IdentityUser> _userManager;

    public AdminController(UserManager<IdentityUser> userManager)
    {
        _userManager = userManager;
    }

    public async Task<IActionResult> Index()
    {
        var users = await _userManager.Users.OrderBy(u => u.Email).ToListAsync();
        var rows = new List<UserRoleRow>();

        foreach (var user in users)
        {
            rows.Add(new UserRoleRow
            {
                Email = user.Email ?? user.UserName ?? string.Empty,
                Roles = (await _userManager.GetRolesAsync(user)).ToList()
            });
        }

        return View(rows);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Assign(string email, string role, bool add)
    {
        if (role is not (DbInitializer.AdminRole or DbInitializer.ConsultaRole))
        {
            TempData["Mensaje"] = "Rol no permitido.";
            return RedirectToAction(nameof(Index));
        }

        var user = await _userManager.FindByEmailAsync(email);
        if (user is null)
        {
            TempData["Mensaje"] = "Usuario no encontrado.";
            return RedirectToAction(nameof(Index));
        }

        var inRole = await _userManager.IsInRoleAsync(user, role);
        if (add && !inRole)
        {
            await _userManager.AddToRoleAsync(user, role);
            TempData["Mensaje"] = $"Rol {role} asignado a {email}.";
        }
        else if (!add && inRole)
        {
            await _userManager.RemoveFromRoleAsync(user, role);
            TempData["Mensaje"] = $"Rol {role} retirado de {email}.";
        }

        return RedirectToAction(nameof(Index));
    }
}
