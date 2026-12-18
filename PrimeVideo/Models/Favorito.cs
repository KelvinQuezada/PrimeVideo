namespace PrimeVideo.Models;

/// <summary>
/// Favorito de un usuario autenticado sobre un contenido del catálogo.
/// ContenidoId referencia content.id (contexto Database First PrimeVideoContext).
/// </summary>
public class Favorito
{
    public int Id { get; set; }

    public string UserId { get; set; } = null!;

    public int ContenidoId { get; set; }

    public DateTime FechaRegistro { get; set; }
}
