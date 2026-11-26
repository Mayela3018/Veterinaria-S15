namespace VeterinariosApi.Modelos;

// Modelo propio del microservicio: NO se comparte con Veterinaria.Api
// Cmvp = número de colegiatura del Colegio Médico Veterinario del Perú
public record Veterinario(
    int Id,
    string Nombres,
    string Especialidad,
    string Cmvp,
    string Telefono,
    string Turno);
