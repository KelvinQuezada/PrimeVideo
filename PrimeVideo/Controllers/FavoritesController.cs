using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PrimeVideo.Data;
using PrimeVideo.Models;
using PrimeVideo.ViewModels;

namespace PrimeVideo.Controllers;

/// <summary>
/// Favoritos: entidad Code First en ApplicationDbContext, contenidos en PrimeVideoContext.
/// </summary>
[Authorize]
public sealed class FavoritesController : Controller
{
    private readonly ApplicationDbContext _appContext;
    private readonly PrimeVideoContext _catalog;
    private readonly UserManager<IdentityUser> _userManager;

    public FavoritesController(
        ApplicationDbContext appContext,
        PrimeVideoContext catalog,
        UserManager<IdentityUser> userManager)
    {
        _appContext = appContext;
        _catalog = catalog;
        _userManager = userManager;
    }

    public async Task<IActionResult> Index()
    {
        var userId = _userManager.GetUserId(User)!;

        var favoritos = await _appContext.Favoritos
            .AsNoTracking()
            .Where(f => f.UserId == userId)
            .OrderByDescending(f => f.FechaRegistro)
            .ToListAsync();

        var ids = favoritos.Select(f => f.ContenidoId).ToList();
        var contents = await _catalog.Contents
            .AsNoTracking()
            .Where(c => ids.Contains(c.Id))
            .ToDictionaryAsync(c => c.Id, c => c.Title);

        var rows = favoritos.Select(f => new FavoriteRow
        {
            Id = f.Id,
            ContenidoId = f.ContenidoId,
            Titulo = contents.TryGetValue(f.ContenidoId, out var title) ? title : "(contenido no disponible)",
            FechaRegistro = f.FechaRegistro
        }).ToList();

        return View(rows);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Add(int contenidoId)
    {
        var userId = _userManager.GetUserId(User)!;
        var exists = await _appContext.Favoritos
            .AnyAsync(f => f.UserId == userId && f.ContenidoId == contenidoId);

        if (!exists && await _catalog.Contents.AnyAsync(c => c.Id == contenidoId))
        {
            _appContext.Favoritos.Add(new Favorito
            {
                UserId = userId,
                ContenidoId = contenidoId,
                FechaRegistro = DateTime.UtcNow
            });
            await _appContext.SaveChangesAsync();
            TempData["Mensaje"] = "Contenido agregado a favoritos.";
        }

        return RedirectToAction("Details", "Catalog", new { id = contenidoId });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Remove(int id)
    {
        var userId = _userManager.GetUserId(User)!;
        var favorito = await _appContext.Favoritos
            .FirstOrDefaultAsync(f => f.Id == id && f.UserId == userId);

        if (favorito is not null)
        {
            _appContext.Favoritos.Remove(favorito);
            await _appContext.SaveChangesAsync();
            TempData["Mensaje"] = "Contenido eliminado de favoritos.";
        }

        return RedirectToAction(nameof(Index));
    }
}
