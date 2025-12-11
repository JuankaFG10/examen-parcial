using Google.Cloud.Firestore;
using Examen_Parcial.Models;

namespace Examen_Parcial.Services;

public class ReportesService
{
    private readonly CollectionReference _usuarios;
    private readonly CollectionReference _prestamos;
    private readonly CollectionReference _libros;
    private readonly CollectionReference _reservas;

    public ReportesService(FirestoreDb db)
    {
        _usuarios = db.Collection("usuarios");
        _prestamos = db.Collection("prestamos");
        _libros = db.Collection("libros");
        _reservas = db.Collection("reservas");
    }

    // ✅ 1. Usuarios morosos
    public async Task<List<object>> UsuariosMorososAsync()
    {
        var usuariosSnapshot = await _usuarios
            .WhereGreaterThan("Multas", 0)
            .GetSnapshotAsync();

        var lista = new List<object>();

        foreach (var doc in usuariosSnapshot.Documents)
        {
            var usuario = doc.ConvertTo<Users>();

            // Contar préstamos vencidos
            var vencidos = await _prestamos
                .WhereEqualTo("UsuarioId", doc.Id)
                .WhereEqualTo("Estado", "activo")
                .WhereLessThan("FechaDevolucionEsperada", DateTime.UtcNow)
                .GetSnapshotAsync();

            lista.Add(new
            {
                UsuarioId = doc.Id,
                Nombre = usuario.Nombre + " " + usuario.Apellido,
                usuario.Correo,
                usuario.Multas,
                PrestamosVencidos = vencidos.Documents.Count
            });
        }

        return lista;
    }

    // ✅ 2. Libros más populares (últimos 30 días)
    public async Task<List<object>> LibrosPopularesAsync()
    {
        DateTime hace30dias = DateTime.UtcNow.AddDays(-30);

        var prestamosSnapshot = await _prestamos
            .WhereGreaterThan("FechaPrestamo", hace30dias)
            .GetSnapshotAsync();

        // Agrupar por libroId
        var conteo = prestamosSnapshot.Documents
            .GroupBy(d => d.ConvertTo<Prestamo>().LibroId)
            .Select(g => new
            {
                LibroId = g.Key,
                CantidadPrestamos = g.Count()
            })
            .OrderByDescending(x => x.CantidadPrestamos)
            .Take(10)
            .ToList();

        var lista = new List<object>();

        foreach (var item in conteo)
        {
            var libroDoc = await _libros.Document(item.LibroId).GetSnapshotAsync();
            if (!libroDoc.Exists) continue;

            var libro = libroDoc.ConvertTo<Libros>();

            // Contar reservas pendientes
            var reservasPendientes = await _reservas
                .WhereEqualTo("LibroId", item.LibroId)
                .WhereEqualTo("Estado", "pendiente")
                .GetSnapshotAsync();

            lista.Add(new
            {
                libro.Titulo,
                libro.Autor,
                item.CantidadPrestamos,
                ReservasPendientes = reservasPendientes.Documents.Count
            });
        }

        return lista;
    }

    // ✅ 3. Historial del usuario autenticado
    public async Task<List<object>> HistorialUsuarioAsync(string usuarioId)
    {
        var prestamosSnapshot = await _prestamos
            .WhereEqualTo("UsuarioId", usuarioId)
            .OrderBy("FechaPrestamo")
            .GetSnapshotAsync();

        var lista = new List<object>();

        foreach (var doc in prestamosSnapshot.Documents)
        {
            var prestamo = doc.ConvertTo<Prestamo>();

            var libroDoc = await _libros.Document(prestamo.LibroId).GetSnapshotAsync();
            var libro = libroDoc.ConvertTo<Libros>();

            lista.Add(new
            {
                PrestamoId = doc.Id,
                Libro = libro.Titulo,
                prestamo.FechaPrestamo,
                prestamo.FechaDevolucionEsperada,
                prestamo.FechaDevolucionReal,
                prestamo.MultaGenerada,
                prestamo.Estado
            });
        }

        return lista;
    }

    // ✅ 4. Préstamos vencidos
    public async Task<List<object>> PrestamosVencidosAsync()
    {
        var snapshot = await _prestamos
            .WhereEqualTo("Estado", "activo")
            .WhereLessThan("FechaDevolucionEsperada", DateTime.UtcNow)
            .GetSnapshotAsync();

        var lista = new List<object>();

        foreach (var doc in snapshot.Documents)
        {
            var prestamo = doc.ConvertTo<Prestamo>();

            var usuarioDoc = await _usuarios.Document(prestamo.UsuarioId).GetSnapshotAsync();
            var usuario = usuarioDoc.ConvertTo<Users>();

            var libroDoc = await _libros.Document(prestamo.LibroId).GetSnapshotAsync();
            var libro = libroDoc.ConvertTo<Libros>();

            int diasRetraso = (DateTime.UtcNow.Date - prestamo.FechaDevolucionEsperada.Date).Days;

            lista.Add(new
            {
                PrestamoId = doc.Id,
                Usuario = usuario.Nombre + " " + usuario.Apellido,
                Libro = libro.Titulo,
                DiasRetraso = diasRetraso
            });
        }

        return lista;
    }
}
