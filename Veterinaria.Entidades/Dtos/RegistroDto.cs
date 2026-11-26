using System.ComponentModel.DataAnnotations;

namespace Veterinaria.Entidades.Dtos;

// No tiene la propiedad Rol: el rol lo decide el servidor, nunca el cliente.
public class RegistroDto
{
    [Required(ErrorMessage = "El correo es obligatorio.")]
    [EmailAddress(ErrorMessage = "El correo no tiene un formato válido.")]
    [StringLength(100, ErrorMessage = "El correo no puede superar los 100 caracteres.")]
    public string Correo { get; set; } = null!;

    [Required(ErrorMessage = "La clave es obligatoria.")]
    [StringLength(100, MinimumLength = 8, ErrorMessage = "La clave debe tener entre 8 y 100 caracteres.")]
    [RegularExpression(@"^(?=.*[A-Za-z])(?=.*\d).+$", ErrorMessage = "La clave debe tener al menos una letra y un número.")]
    public string Clave { get; set; } = null!;
}