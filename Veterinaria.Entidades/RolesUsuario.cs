namespace Veterinaria.Entidades;

// Roles propios del negocio de la veterinaria.
// Se usan como constantes para no escribir los nombres "a mano" en cada [Authorize].
public static class RolesUsuario
{
    public const string Recepcionista = "Recepcionista";
    public const string Veterinario = "Veterinario";
}