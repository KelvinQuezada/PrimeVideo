using PrimeVideo.Models.Generated;

namespace PrimeVideo.ViewModels;

public sealed class ContentCardViewModel
{
    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string ContentType { get; set; } = string.Empty;
    public short? ReleaseYear { get; set; }
    public string? Rating { get; set; }
    public string? DurationText { get; set; }

    public string TipoLegible => ContentType switch
    {
        "MOVIE" => "Película",
        "TV_SHOW" => "Serie",
        _ => "Otro"
    };
}

public sealed class CatalogIndexViewModel
{
    public List<ContentCardViewModel> Items { get; set; } = new();
    public int Total { get; set; }
    public int Page { get; set; } = 1;
    public int PageSize { get; set; } = 12;
    public string? Query { get; set; }
    public string? Tipo { get; set; }

    public int TotalPages => Math.Max(1, (int)Math.Ceiling(Total / (double)PageSize));
}

public sealed class ContentDetailViewModel
{
    public Content Content { get; set; } = null!;
    public List<string> Genres { get; set; } = new();
    public List<string> Countries { get; set; } = new();
    public List<string> Cast { get; set; } = new();
    public List<string> Directors { get; set; } = new();

    public string TipoLegible => Content.ContentType switch
    {
        "MOVIE" => "Película",
        "TV_SHOW" => "Serie",
        _ => "Otro"
    };
}

public sealed class DistributionRow
{
    public string TipoContenido { get; set; } = string.Empty;
    public int Cantidad { get; set; }

    public string TipoLegible => TipoContenido switch
    {
        "MOVIE" => "Películas",
        "TV_SHOW" => "Series",
        _ => "Otros"
    };
}

public sealed class TopYearRow
{
    public short Anio { get; set; }
    public int Cantidad { get; set; }
}

public sealed class FavoriteRow
{
    public int Id { get; set; }
    public int ContenidoId { get; set; }
    public string Titulo { get; set; } = string.Empty;
    public DateTime FechaRegistro { get; set; }
}

public sealed class UserRoleRow
{
    public string Email { get; set; } = string.Empty;
    public List<string> Roles { get; set; } = new();
}
