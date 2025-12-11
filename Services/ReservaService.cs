using Google.Cloud.Firestore;
using Examen_Parcial.Models;

namespace Examen_Parcial.Services;

public class ReservaService
{
    private readonly CollectionReference _reservas;
    private readonly CollectionReference _libros;

    public ReservaService(FirestoreDb db)
    {
        _reservas = db.Collection("reservas");
        _libros = db.Collection("libros");
    }

    // ✅ Crear reserva
    public async Task<string> CrearReservaAsync(Reserva reserva)
    {
        // 1. Validar libro
        var libroDoc = await _libros.Document(reserva.LibroId).GetSnapshotAsync();
        if (!libroDoc.Exists)
            throw new Exception("El libro no existe.");

        var libro = libroDoc.ConvertTo<Libros>();

        if (libro.CopiasDisponibles > 0)
            throw new Exception("El libro tiene copias disponibles. No se puede reservar.");

        // 2. Validar que el usuario no tenga reserva pendiente o notificada
        var reservasUsuario = await _reservas
            .WhereEqualTo("UsuarioId", reserva.UsuarioId)
            .WhereEqualTo("LibroId", reserva.LibroId)
            .WhereIn("Estado", new[] { "pendiente", "notificada" })
            .GetSnapshotAsync();

        if (reservasUsuario.Documents.Count > 0)
            throw new Exception("El usuario ya tiene una reserva pendiente o notificada para este libro.");

        // 3. Calcular prioridad
        var reservasPendientes = await _reservas
            .WhereEqualTo("LibroId", reserva.LibroId)
            .WhereEqualTo("Estado", "pendiente")
            .GetSnapshotAsync();

        int prioridad = reservasPendientes.Documents.Count + 1;

        // 4. Crear reserva
        reserva.FechaReserva = DateTime.UtcNow;
        reserva.Estado = "pendiente";
        reserva.Prioridad = prioridad;
        reserva.FechaNotificacion = null;
        reserva.FechaExpiracion = null;

        DocumentReference doc = await _reservas.AddAsync(reserva);
        return doc.Id;
    }

    // ✅ Listar reservas del usuario
    public async Task<List<object>> ObtenerMisReservasAsync(string usuarioId)
    {
        var snapshot = await _reservas
            .WhereEqualTo("UsuarioId", usuarioId)
            .OrderBy("FechaReserva")
            .GetSnapshotAsync();

        var lista = new List<object>();

        foreach (var doc in snapshot.Documents)
        {
            var reserva = doc.ConvertTo<Reserva>();

            // Obtener info del libro
            var libroDoc = await _libros.Document(reserva.LibroId).GetSnapshotAsync();
            var libro = libroDoc.ConvertTo<Libros>();

            lista.Add(new
            {
                ReservaId = doc.Id,
                Libro = libro.Titulo,
                reserva.Estado,
                reserva.Prioridad,
                reserva.FechaReserva
            });
        }

        return lista;
    }

    // ✅ Cancelar reserva
    public async Task CancelarReservaAsync(string reservaId, string usuarioId)
    {
        var doc = await _reservas.Document(reservaId).GetSnapshotAsync();
        if (!doc.Exists)
            throw new Exception("La reserva no existe.");

        var reserva = doc.ConvertTo<Reserva>();

        // Validar que pertenece al usuario
        if (reserva.UsuarioId != usuarioId)
            throw new Exception("No puedes cancelar una reserva que no te pertenece.");

        // Validar estado
        if (reserva.Estado != "pendiente" && reserva.Estado != "notificada")
            throw new Exception("Solo se pueden cancelar reservas pendientes o notificadas.");

        // 1. Cancelar reserva
        reserva.Estado = "cancelada";
        await _reservas.Document(reservaId).SetAsync(reserva, SetOptions.MergeAll);

        // 2. Reordenar prioridades
        var restantes = await _reservas
            .WhereEqualTo("LibroId", reserva.LibroId)
            .WhereEqualTo("Estado", "pendiente")
            .OrderBy("Prioridad")
            .GetSnapshotAsync();

        int nuevaPrioridad = 1;

        foreach (var r in restantes.Documents)
        {
            var res = r.ConvertTo<Reserva>();
            res.Prioridad = nuevaPrioridad++;
            await _reservas.Document(r.Id).SetAsync(res, SetOptions.MergeAll);
        }
    }
}
