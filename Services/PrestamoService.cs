using Google.Cloud.Firestore;
using Examen_Parcial.Models;

namespace Examen_Parcial.Services;

public class PrestamoService
{
    private readonly CollectionReference _prestamos;
    private readonly CollectionReference _usuarios;
    private readonly CollectionReference _libros;
    private readonly CollectionReference _reservas;

    public PrestamoService(FirestoreDb db)
    {
        _prestamos = db.Collection("prestamos");
        _usuarios = db.Collection("usuarios");
        _libros = db.Collection("libros");
        _reservas = db.Collection("reservas");
    }

    // ✅ Crear préstamo
    public async Task<string> CrearPrestamoAsync(Prestamo prestamo)
    {
        // 1. Validar usuario
        var usuarioDoc = await _usuarios.Document(prestamo.UsuarioId).GetSnapshotAsync();
        if (!usuarioDoc.Exists)
            throw new Exception("El usuario no existe.");

        var usuario = usuarioDoc.ConvertTo<Users>();

        // 2. Validar multas
        if (usuario.Multas > 500)
            throw new Exception("El usuario tiene multas mayores a 500 Lempiras.");

        // 3. Validar préstamos activos (<= 3)
        var prestamosUsuario = await _prestamos
            .WhereEqualTo("UsuarioId", prestamo.UsuarioId)
            .WhereEqualTo("Estado", "activo")
            .GetSnapshotAsync();

        if (prestamosUsuario.Documents.Count >= 3)
            throw new Exception("El usuario ya tiene 3 préstamos activos.");

        // 4. Validar libro
        var libroDoc = await _libros.Document(prestamo.LibroId).GetSnapshotAsync();
        if (!libroDoc.Exists)
            throw new Exception("El libro no existe.");

        var libro = libroDoc.ConvertTo<Libros>();

        if (libro.CopiasDisponibles <= 0)
            throw new Exception("No hay copias disponibles de este libro.");

        // 5. Actualizar copias del libro
        libro.CopiasDisponibles -= 1;
        await _libros.Document(prestamo.LibroId).SetAsync(libro, SetOptions.MergeAll);

        // 6. Configurar préstamo
        prestamo.FechaPrestamo = DateTime.UtcNow;
        prestamo.FechaDevolucionEsperada = prestamo.FechaPrestamo.AddDays(14);
        prestamo.FechaDevolucionReal = null;
        prestamo.DiasRetraso = 0;
        prestamo.MultaGenerada = 0;
        prestamo.Estado = "activo";
        prestamo.Renovaciones = 0;

        DocumentReference doc = await _prestamos.AddAsync(prestamo);
        return doc.Id;
    }

    // ✅ Devolver préstamo
    public async Task DevolverPrestamoAsync(string prestamoId)
    {
        var prestamoDoc = await _prestamos.Document(prestamoId).GetSnapshotAsync();
        if (!prestamoDoc.Exists)
            throw new Exception("El préstamo no existe.");

        var prestamo = prestamoDoc.ConvertTo<Prestamo>();

        if (prestamo.Estado != "activo")
            throw new Exception("Solo se pueden devolver préstamos activos.");

        // 1. Registrar fechaDevolucionReal
        prestamo.FechaDevolucionReal = DateTime.UtcNow;

        // 2. Calcular días de retraso
        int diasRetraso = 0;
        if (prestamo.FechaDevolucionReal > prestamo.FechaDevolucionEsperada)
        {
            diasRetraso = (prestamo.FechaDevolucionReal.Value.Date - prestamo.FechaDevolucionEsperada.Date).Days;
        }

        prestamo.DiasRetraso = diasRetraso;

        // 3. Calcular multa (50 L/día)
        double multa = diasRetraso > 0 ? diasRetraso * 50 : 0;
        prestamo.MultaGenerada = multa;

        // 4. Actualizar multas del usuario
        var usuarioDoc = await _usuarios.Document(prestamo.UsuarioId).GetSnapshotAsync();
        if (!usuarioDoc.Exists)
            throw new Exception("El usuario del préstamo no existe.");

        var usuario = usuarioDoc.ConvertTo<Users>();
        usuario.Multas += multa;
        await _usuarios.Document(prestamo.UsuarioId).SetAsync(usuario, SetOptions.MergeAll);

        // 5. Incrementar copiasDisponibles del libro
        var libroDoc = await _libros.Document(prestamo.LibroId).GetSnapshotAsync();
        if (!libroDoc.Exists)
            throw new Exception("El libro del préstamo no existe.");

        var libro = libroDoc.ConvertTo<Libros>();
        libro.CopiasDisponibles += 1;
        await _libros.Document(prestamo.LibroId).SetAsync(libro, SetOptions.MergeAll);

        // 6. Cambiar estado del préstamo
        prestamo.Estado = "devuelto";
        await _prestamos.Document(prestamoId).SetAsync(prestamo, SetOptions.MergeAll);

        // 7. Si hay reservas pendientes, notificar la primera
        var reservasPendientes = await _reservas
            .WhereEqualTo("LibroId", prestamo.LibroId)
            .WhereEqualTo("Estado", "pendiente")
            .OrderBy("Prioridad")
            .GetSnapshotAsync();

        if (reservasPendientes.Documents.Count > 0)
        {
            var primeraReservaDoc = reservasPendientes.Documents[0];
            var reserva = primeraReservaDoc.ConvertTo<Reserva>();

            reserva.Estado = "notificada";
            reserva.FechaNotificacion = DateTime.UtcNow;
            reserva.FechaExpiracion = reserva.FechaNotificacion.Value.AddHours(48);

            await _reservas.Document(primeraReservaDoc.Id).SetAsync(reserva, SetOptions.MergeAll);
        }
    }
}
