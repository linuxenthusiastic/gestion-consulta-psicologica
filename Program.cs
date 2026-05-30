using ConsultorioMora;

var servicio = new ConsultaService();
bool salir = false;

Console.WriteLine("=== Sistema de Gestión — Consultorio Dra. Valentina Mora ===\n");

while (!salir)
{
    Console.WriteLine("\n--- MENÚ PRINCIPAL ---");
    Console.WriteLine("1. Registrar paciente (HU01)");
    Console.WriteLine("2. Agendar cita (HU02)");
    Console.WriteLine("3. Cancelar cita (HU03)");
    Console.WriteLine("4. Registrar nota de sesión (HU04)");
    Console.WriteLine("5. Buscar paciente (HU05)");
    Console.WriteLine("6. Ver agenda del día (HU06)");
    Console.WriteLine("7. Ver historial de paciente (HU07)");
    Console.WriteLine("8. Actualizar datos de paciente (HU08)");
    Console.WriteLine("9. Listar pacientes");
    Console.WriteLine("10. Listar citas");
    Console.WriteLine("11. Marcar cita como realizada");
    Console.WriteLine("0. Salir");
    Console.Write("\nOpción: ");

    string opcion = Console.ReadLine()?.Trim() ?? "0";

    try
    {
        switch (opcion)
        {
            case "1":
                RegistrarPaciente();
                break;
            case "2":
                AgendarCita();
                break;
            case "3":
                CancelarCita();
                break;
            case "4":
                RegistrarNota();
                break;
            case "5":
                BuscarPaciente();
                break;
            case "6":
                VerAgendaDia();
                break;
            case "7":
                VerHistorialPaciente();
                break;
            case "8":
                ActualizarPaciente();
                break;
            case "9":
                ListarPacientes();
                break;
            case "10":
                ListarCitas();
                break;
            case "11":
                MarcarRealizada();
                break;
            case "0":
                salir = true;
                Console.WriteLine("Hasta luego.");
                break;
            default:
                Console.WriteLine("Opción no válida. Intente nuevamente.");
                break;
        }
    }
    catch (Exception ex)
    {
        Console.WriteLine($"Error inesperado: {ex.Message}");
    }
}

void RegistrarPaciente()
{
    Console.WriteLine("\n--- Registrar Paciente ---");
    Console.Write("RUT (ej: 12345678-9): ");
    string rut = Console.ReadLine()?.Trim() ?? "";

    Console.Write("Nombre: ");
    string nombre = Console.ReadLine()?.Trim() ?? "";

    Console.Write("Apellido: ");
    string apellido = Console.ReadLine()?.Trim() ?? "";

    Console.Write("Teléfono (9 dígitos): ");
    string telefono = Console.ReadLine()?.Trim() ?? "";

    Console.Write("Email: ");
    string email = Console.ReadLine()?.Trim() ?? "";

    Console.Write("Fecha de nacimiento (dd/MM/yyyy): ");
    string fechaStr = Console.ReadLine()?.Trim() ?? "";

    if (!DateTime.TryParseExact(fechaStr, "dd/MM/yyyy",
        System.Globalization.CultureInfo.InvariantCulture,
        System.Globalization.DateTimeStyles.None, out DateTime fechaNac))
    {
        Console.WriteLine("Error: formato de fecha inválido. Use dd/MM/yyyy.");
        return;
    }

    servicio.RegistrarPaciente(rut, nombre, apellido, telefono, email, fechaNac);
}

void AgendarCita()
{
    Console.WriteLine("\n--- Agendar Cita ---");
    Console.Write("RUT del paciente: ");
    string rut = Console.ReadLine()?.Trim() ?? "";

    Console.Write("Fecha y hora (dd/MM/yyyy HH:mm): ");
    string fechaStr = Console.ReadLine()?.Trim() ?? "";

    if (!DateTime.TryParseExact(fechaStr, "dd/MM/yyyy HH:mm",
        System.Globalization.CultureInfo.InvariantCulture,
        System.Globalization.DateTimeStyles.None, out DateTime fechaHora))
    {
        Console.WriteLine("Error: formato inválido. Use dd/MM/yyyy HH:mm.");
        return;
    }

    Console.Write("Duración en minutos (Enter para 50): ");
    string durStr = Console.ReadLine()?.Trim() ?? "";
    int duracion = string.IsNullOrEmpty(durStr) ? 50 : int.TryParse(durStr, out int d) ? d : 50;

    Console.Write("Motivo de consulta: ");
    string motivo = Console.ReadLine()?.Trim() ?? "";

    servicio.AgendarCita(rut, fechaHora, duracion, motivo);
}

void CancelarCita()
{
    Console.WriteLine("\n--- Cancelar Cita ---");
    Console.Write("ID de la cita: ");
    if (!int.TryParse(Console.ReadLine()?.Trim(), out int id))
    {
        Console.WriteLine("Error: ID inválido.");
        return;
    }
    servicio.CancelarCita(id);
}

void RegistrarNota()
{
    Console.WriteLine("\n--- Registrar Nota de Sesión ---");
    Console.Write("ID de la cita: ");
    if (!int.TryParse(Console.ReadLine()?.Trim(), out int id))
    {
        Console.WriteLine("Error: ID inválido.");
        return;
    }
    Console.Write("Nota clínica (mínimo 10 caracteres): ");
    string nota = Console.ReadLine()?.Trim() ?? "";
    servicio.RegistrarNotaSesion(id, nota);
}

void BuscarPaciente()
{
    Console.WriteLine("\n--- Buscar Paciente ---");
    Console.Write("Ingrese RUT o nombre: ");
    string criterio = Console.ReadLine()?.Trim() ?? "";
    var resultados = servicio.BuscarPaciente(criterio);
    if (resultados.Any())
    {
        foreach (var p in resultados)
            Console.WriteLine($"  {p}");
    }
}

void VerAgendaDia()
{
    Console.WriteLine("\n--- Agenda del Día ---");
    Console.Write("Fecha (dd/MM/yyyy, Enter para hoy): ");
    string fechaStr = Console.ReadLine()?.Trim() ?? "";
    DateTime fecha = string.IsNullOrEmpty(fechaStr) ? DateTime.Today
        : DateTime.TryParseExact(fechaStr, "dd/MM/yyyy",
            System.Globalization.CultureInfo.InvariantCulture,
            System.Globalization.DateTimeStyles.None, out DateTime f) ? f : DateTime.Today;

    var citas = servicio.ObtenerAgendaDia(fecha);
    if (!citas.Any())
        Console.WriteLine("No hay citas programadas para este día.");
    else
        foreach (var c in citas)
            Console.WriteLine($"  {c}");
}

void VerHistorialPaciente()
{
    Console.WriteLine("\n--- Historial de Paciente ---");
    Console.Write("RUT del paciente: ");
    string rut = Console.ReadLine()?.Trim() ?? "";
    var historial = servicio.ObtenerHistorialPaciente(rut);
    if (historial.Any())
        foreach (var c in historial)
        {
            Console.WriteLine($"  {c}");
            if (!string.IsNullOrEmpty(c.NotaClinica))
                Console.WriteLine($"    Nota: {c.NotaClinica}");
        }
    else if (!string.IsNullOrEmpty(rut))
        Console.WriteLine("Este paciente no tiene citas registradas.");
}

void ActualizarPaciente()
{
    Console.WriteLine("\n--- Actualizar Datos de Paciente ---");
    Console.Write("RUT del paciente: ");
    string rut = Console.ReadLine()?.Trim() ?? "";
    Console.Write("Nuevo teléfono (9 dígitos): ");
    string tel = Console.ReadLine()?.Trim() ?? "";
    Console.Write("Nuevo email: ");
    string email = Console.ReadLine()?.Trim() ?? "";
    servicio.ActualizarPaciente(rut, tel, email);
}

void ListarPacientes()
{
    var lista = servicio.ObtenerPacientes();
    if (!lista.Any()) { Console.WriteLine("No hay pacientes registrados."); return; }
    Console.WriteLine("\n--- Pacientes registrados ---");
    foreach (var p in lista)
        Console.WriteLine($"  {p}");
}

void ListarCitas()
{
    var lista = servicio.ObtenerCitas();
    if (!lista.Any()) { Console.WriteLine("No hay citas registradas."); return; }
    Console.WriteLine("\n--- Citas registradas ---");
    foreach (var c in lista)
        Console.WriteLine($"  {c}");
}

void MarcarRealizada()
{
    Console.Write("ID de la cita a marcar como realizada: ");
    if (!int.TryParse(Console.ReadLine()?.Trim(), out int id))
    {
        Console.WriteLine("Error: ID inválido.");
        return;
    }
    servicio.MarcarCitaRealizada(id);
}
