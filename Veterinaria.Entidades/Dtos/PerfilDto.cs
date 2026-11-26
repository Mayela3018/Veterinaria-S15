namespace Veterinaria.Entidades.Dtos;

// Datos que se leen de los claims del token (no de la base de datos)
public class PerfilDto
{
    public int Id { get; set; }

    public string Correo { get; set; } = null!;

    public string Rol { get; set; } = null!;
}