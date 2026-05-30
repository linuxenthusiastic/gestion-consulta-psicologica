namespace ConsultorioMora;

public class Paciente
{
    public string Rut { get; set; } = string.Empty;
    public string Nombre { get; set; } = string.Empty;
    public string Apellido { get; set; } = string.Empty;
    public string Telefono { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public DateTime FechaNacimiento { get; set; }
    public bool Activo { get; set; } = true;
    public DateTime FechaRegistro { get; set; } = DateTime.Now;

    public override string ToString() =>
        $"{Rut} | {Nombre} {Apellido} | Tel: {Telefono} | {(Activo ? "Activo" : "Inactivo")}";
}
