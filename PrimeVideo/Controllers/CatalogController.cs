using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PrimeVideo.Data;
using PrimeVideo.Models.Generated;
using PrimeVideo.ViewModels;

namespace PrimeVideo.Controllers;

/// <summary>
/// Catálogo audiovisual: listado, búsqueda por título, filtro por tipo y detalle.
/// Consultas LINQ ejecutadas por Entity Framework Core sobre PostgreSQL.
/// </summary>
[Authorize]
public sealed class CatalogController : Controller
{
    private const int PageSize = 12;
    private readonly PrimeVideoContext _context;

    public CatalogController(PrimeVideoContext context)
    {
        _context = context;
    }

    public async Task<IActionResult> Index(string? q, string? tipo, int page = 1)
    {
        if (page < 1)
        {
            page = 1;
        }

        var query = _context.Contents.AsNoTracking().AsQueryable();

        if (!string.IsNullOrWhiteSpace(q))
        {
            query = query.Where(c => EF.Functions.ILike(c.Title, $"%{q.Trim()}%"));
        }

        if (!string.IsNullOrWhiteSpace(tipo))
        {
            query = query.Where(c => c.ContentType == tipo);
        }

        var total = await query.CountAsync();

        var items = await query
            .OrderBy(c => c.Title)
            .Skip((page - 1) * PageSize)
            .Take(PageSize)
            .Select(c => new ContentCardViewModel
            {
                Id = c.Id,
                Title = c.Title,
                ContentType = c.ContentType,
                ReleaseYear = c.ReleaseYear,
                Rating = c.Rating,
                DurationText = c.DurationText
            })
            .ToListAsync();

        return View(new CatalogIndexViewModel
        {
            Items = items,
            Total = total,
            Page = page,
            PageSize = PageSize,
            Query = q,
            Tipo = tipo
        });
    }

    public async Task<IActionResult> Details(int id)
    {
        var content = await _context.Contents
            .AsNoTracking()
            .Include(c => c.Genres)
            .Include(c => c.Countries)
            .Include(c => c.ContentPeople)
                .ThenInclude(cp => cp.Person)
            .FirstOrDefaultAsync(c => c.Id == id);

        if (content is null)
        {
            return NotFound();
        }

        var model = new ContentDetailViewModel
        {
            Content = content,
            Genres = content.Genres.Select(g => g.Name).OrderBy(n => n).ToList(),
            Countries = content.Countries.Select(c => c.Name).OrderBy(n => n).ToList(),
            Cast = content.ContentPeople
                .Where(cp => cp.Role == "CAST")
                .OrderBy(cp => cp.CreditOrder)
                .Select(cp => cp.Person.Name)
                .ToList(),
            Directors = content.ContentPeople
                .Where(cp => cp.Role == "DIRECTOR")
                .Select(cp => cp.Person.Name)
                .ToList()
        };

        return View(model);
    }
}
