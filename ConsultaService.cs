namespace ConsultorioMora;

public class ConsultaService
{
    private readonly List<Paciente> _pacientes = new();
    private readonly List<Cita> _citas = new();
    private int _nextCitaId = 1;

    // HU01 — Registrar paciente
    public bool RegistrarPaciente(string rut, string nombre, string apellido,
        string telefono, string email, DateTime fechaNacimiento)
    {
        if (string.IsNullOrWhiteSpace(nombre))
        {
            Console.WriteLine("Error: el nombre del paciente es obligatorio.");
            return false;
        }

        if (string.IsNullOrWhiteSpace(apellido))
        {
            Console.WriteLine("Error: el apellido del paciente es obligatorio.");
            return false;
        }

        if (string.IsNullOrWhiteSpace(rut))
        {
            Console.WriteLine("Error: el RUT es obligatorio.");
            return false;
        }

        if (_pacientes.Any(p => p.Rut.Equals(rut, StringComparison.OrdinalIgnoreCase)))
        {
            Console.WriteLine("Error: ya existe un paciente registrado con ese RUT.");
            return false;
        }

        // Val. límite: teléfono con exactamente 9 dígitos
        if (telefono.Length != 9 || !telefono.All(char.IsDigit))
        {
            Console.WriteLine("Error: el teléfono debe contener exactamente 9 dígitos.");
            return false;
        }

        var paciente = new Paciente
        {
            Rut = rut,
            Nombre = nombre,
            Apellido = apellido,
            Telefono = telefono,
            Email = email,
            FechaNacimiento = fechaNacimiento,
            Activo = true,
            FechaRegistro = DateTime.Now
        };

        _pacientes.Add(paciente);
        Console.WriteLine("Paciente registrado correctamente.");
        return true;
    }

    // HU02 — Agendar cita
    public bool AgendarCita(string rutPaciente, DateTime fechaHora, int duracionMinutos, string motivo)
    {
        var paciente = _pacientes.FirstOrDefault(p =>
            p.Rut.Equals(rutPaciente, StringComparison.OrdinalIgnoreCase));

        if (paciente == null)
        {
            Console.WriteLine("Error: paciente no encontrado.");
            return false;
        }

        // Val. negocio: paciente debe estar activo
        if (!paciente.Activo)
        {
            Console.WriteLine("Error: no se pueden agendar citas para pacientes inactivos.");
            return false;
        }

        // Val. límite: la fecha debe ser estrictamente futura
        if (fechaHora <= DateTime.Now)
        {
            Console.WriteLine("Error: la fecha de la cita debe ser posterior al momento actual.");
            return false;
        }

        // Val. negocio: no debe haber cruce de horario con otra cita pendiente
        bool cruceHorario = _citas.Any(c =>
            c.Estado == EstadoCita.Pendiente &&
            fechaHora < c.FechaHora.AddMinutes(c.DuracionMinutos) &&
            fechaHora.AddMinutes(duracionMinutos) > c.FechaHora);

        if (cruceHorario)
        {
            Console.WriteLine("Error: el horario seleccionado ya está ocupado.");
            return false;
        }

        var cita = new Cita
        {
            Id = _nextCitaId++,
            RutPaciente = rutPaciente,
            FechaHora = fechaHora,
            DuracionMinutos = duracionMinutos,
            Estado = EstadoCita.Pendiente,
            Motivo = motivo
        };

        _citas.Add(cita);
        Console.WriteLine($"Cita agendada correctamente. ID: {cita.Id}");
        return true;
    }

    // HU03 — Cancelar cita
    public bool CancelarCita(int citaId)
    {
        var cita = _citas.FirstOrDefault(c => c.Id == citaId);

        if (cita == null)
        {
            Console.WriteLine("Error: cita no encontrada.");
            return false;
        }

        // Val. negocio: no se puede cancelar una cita ya cancelada
        if (cita.Estado == EstadoCita.Cancelada)
        {
            Console.WriteLine("Error: la cita ya se encuentra cancelada.");
            return false;
        }

        // Val. negocio: no se puede cancelar una cita ya realizada
        if (cita.Estado == EstadoCita.Realizada)
        {
            Console.WriteLine("Error: no es posible cancelar una cita que ya fue realizada.");
            return false;
        }

        // Val. límite: advertencia si la cita es en menos de 24 horas
        if ((cita.FechaHora - DateTime.Now).TotalHours < 24)
        {
            Console.Write("Advertencia: la cita es en menos de 24 horas. ¿Desea continuar con la cancelación? (s/n): ");
            string confirmacion = Console.ReadLine()?.Trim().ToLower() ?? "n";
            if (confirmacion != "s")
            {
                Console.WriteLine("Cancelación abortada.");
                return false;
            }
        }

        cita.Estado = EstadoCita.Cancelada;
        Console.WriteLine("Cita cancelada correctamente.");
        return true;
    }

    // HU04 — Registrar nota de sesión
    public bool RegistrarNotaSesion(int citaId, string nota)
    {
        var cita = _citas.FirstOrDefault(c => c.Id == citaId);

        if (cita == null)
        {
            Console.WriteLine("Error: cita no encontrada.");
            return false;
        }

        if (cita.Estado != EstadoCita.Realizada)
        {
            Console.WriteLine("Error: solo se pueden registrar notas para citas realizadas.");
            return false;
        }

        if (!string.IsNullOrWhiteSpace(cita.NotaClinica))
        {
            Console.WriteLine("Error: esta cita ya tiene una nota clínica registrada.");
            return false;
        }

        // Val. límite: mínimo 10 caracteres
        if (nota.Trim().Length < 10)
        {
            Console.WriteLine("Error: la nota clínica debe tener al menos 10 caracteres.");
            return false;
        }

        cita.NotaClinica = nota.Trim();
        Console.WriteLine("Nota clínica registrada correctamente.");
        return true;
    }

    // HU05 — Buscar paciente
    public List<Paciente> BuscarPaciente(string criterio)
    {
        if (string.IsNullOrWhiteSpace(criterio))
        {
            Console.WriteLine("Error: debe ingresar al menos un criterio de búsqueda.");
            return new List<Paciente>();
        }

        var resultado = _pacientes.Where(p =>
            p.Rut.Contains(criterio, StringComparison.OrdinalIgnoreCase) ||
            p.Nombre.Contains(criterio, StringComparison.OrdinalIgnoreCase) ||
            p.Apellido.Contains(criterio, StringComparison.OrdinalIgnoreCase)).ToList();

        if (!resultado.Any())
            Console.WriteLine("No se encontraron pacientes con ese criterio.");

        return resultado;
    }

    // HU06 — Ver agenda del día
    public List<Cita> ObtenerAgendaDia(DateTime fecha)
    {
        return _citas
            .Where(c => c.FechaHora.Date == fecha.Date)
            .OrderBy(c => c.FechaHora)
            .ToList();
    }

    // HU07 — Ver historial de paciente
    public List<Cita> ObtenerHistorialPaciente(string rut)
    {
        var paciente = _pacientes.FirstOrDefault(p =>
            p.Rut.Equals(rut, StringComparison.OrdinalIgnoreCase));

        if (paciente == null)
        {
            Console.WriteLine("Error: paciente no encontrado.");
            return new List<Cita>();
        }

        return _citas
            .Where(c => c.RutPaciente.Equals(rut, StringComparison.OrdinalIgnoreCase))
            .OrderByDescending(c => c.FechaHora)
            .ToList();
    }

    // HU08 — Actualizar datos del paciente
    public bool ActualizarPaciente(string rut, string nuevoTelefono, string nuevoEmail)
    {
        var paciente = _pacientes.FirstOrDefault(p =>
            p.Rut.Equals(rut, StringComparison.OrdinalIgnoreCase));

        if (paciente == null)
        {
            Console.WriteLine("Error: paciente no encontrado.");
            return false;
        }

        if (nuevoTelefono.Length != 9 || !nuevoTelefono.All(char.IsDigit))
        {
            Console.WriteLine("Error: el teléfono debe contener exactamente 9 dígitos.");
            return false;
        }

        paciente.Telefono = nuevoTelefono;
        paciente.Email = nuevoEmail;
        Console.WriteLine("Datos del paciente actualizados correctamente.");
        return true;
    }

    // Marcar cita como realizada (utilidad para demo)
    public bool MarcarCitaRealizada(int citaId)
    {
        var cita = _citas.FirstOrDefault(c => c.Id == citaId);
        if (cita == null || cita.Estado != EstadoCita.Pendiente)
        {
            Console.WriteLine("Error: cita no encontrada o no está en estado Pendiente.");
            return false;
        }
        cita.Estado = EstadoCita.Realizada;
        Console.WriteLine("Cita marcada como realizada.");
        return true;
    }

    public List<Paciente> ObtenerPacientes() => new(_pacientes);
    public List<Cita> ObtenerCitas() => new(_citas);
}
