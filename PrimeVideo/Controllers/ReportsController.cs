using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PrimeVideo.Data;
using PrimeVideo.ViewModels;

namespace PrimeVideo.Controllers;

/// <summary>
/// Reportes LINQ (Reporte A y B). Acceso restringido al rol Administrador.
/// </summary>
[Authorize(Policy = "AdminOnly")]
public sealed class ReportsController : Controller
{
    private readonly PrimeVideoContext _context;

    public ReportsController(PrimeVideoContext context)
    {
        _context = context;
    }

    /// <summary>
    /// Reporte A: distribución del catálogo agrupada por tipo de contenido.
    /// </summary>
    public async Task<IActionResult> Distribution()
    {
        var rows = await _context.Contents
            .AsNoTracking()
            .GroupBy(c => c.ContentType)
            .Select(g => new DistributionRow
            {
                TipoContenido = g.Key,
                Cantidad = g.Count()
            })
            .OrderByDescending(r => r.Cantidad)
            .ToListAsync();

        ViewBag.Total = rows.Sum(r => r.Cantidad);
        return View(rows);
    }

    /// <summary>
    /// Reporte B: cinco años con mayor cantidad de contenido (excluye nulos).
    /// </summary>
    public async Task<IActionResult> TopYears()
    {
        var rows = await _context.Contents
            .AsNoTracking()
            .Where(c => c.ReleaseYear.HasValue)
            .GroupBy(c => c.ReleaseYear!.Value)
            .Select(g => new TopYearRow
            {
                Anio = g.Key,
                Cantidad = g.Count()
            })
            .OrderByDescending(r => r.Cantidad)
            .ThenBy(r => r.Anio)
            .Take(5)
            .ToListAsync();

        return View(rows);
    }
}
