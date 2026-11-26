namespace Veterinaria.Entidades.Dtos;

// DTO de lectura del usuario: nunca expone el ClaveHash
public class UsuarioDto
{
    public int Id { get; set; }

    public string Correo { get; set; } = null!;

    public string Rol { get; set; } = null!;
}