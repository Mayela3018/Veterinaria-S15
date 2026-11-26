namespace Veterinaria.Entidades;

public partial class Usuario
{
    public int Id { get; set; }

    public string Correo { get; set; } = null!;

    // Solo se guarda el hash BCrypt, nunca la clave en texto
    public string ClaveHash { get; set; } = null!;

    // "Recepcionista" o "Veterinario" (lo asigna el servidor)
    public string Rol { get; set; } = null!;
}