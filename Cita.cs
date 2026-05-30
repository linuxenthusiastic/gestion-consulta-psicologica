namespace ConsultorioMora;

public enum EstadoCita
{
    Pendiente,
    Realizada,
    Cancelada
}

public class Cita
{
    public int Id { get; set; }
    public string RutPaciente { get; set; } = string.Empty;
    public DateTime FechaHora { get; set; }
    public int DuracionMinutos { get; set; } = 50;
    public EstadoCita Estado { get; set; } = EstadoCita.Pendiente;
    public string Motivo { get; set; } = string.Empty;
    public string NotaClinica { get; set; } = string.Empty;

    public override string ToString() =>
        $"[{Id}] {FechaHora:dd/MM/yyyy HH:mm} | Paciente: {RutPaciente} | {Estado} | Motivo: {Motivo}";
}
