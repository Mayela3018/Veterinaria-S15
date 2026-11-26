namespace Veterinaria.Negocio.Configuracion;

// Se llena con la sección "Jwt" de la configuración (appsettings)
public class JwtOpciones
{
    public string Clave { get; set; } = string.Empty;

    public string Emisor { get; set; } = string.Empty;

    public string Audiencia { get; set; } = string.Empty;

    public int Minutos { get; set; }
}