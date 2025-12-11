using Google.Cloud.Firestore;
using Examen_Parcial.Models;

namespace Examen_Parcial.Services;

public class LibrosService
{
    private readonly CollectionReference _libros;
    private readonly CollectionReference _prestamos;
    private readonly CollectionReference _reservas;

    public LibrosService(FirestoreDb db)
    {
        _libros = db.Collection("libros");
        _prestamos = db.Collection("prestamos");
        _reservas = db.Collection("reservas");
    }

    // ✅ Crear libro
    public async Task<string> CrearLibroAsync(Libros libro)
    {
        // Validar ISBN único
        var isbnQuery = await _libros.WhereEqualTo("Isbn", libro.Isbn).GetSnapshotAsync();
        if (isbnQuery.Documents.Count > 0)
            throw new Exception("El ISBN ya está registrado.");

        // Validar copias
        if (libro.CopiasDisponibles > libro.CopiasTotal)
            throw new Exception("Las copias disponibles no pueden exceder las copias totales.");

        libro.FechaIngreso = DateTime.UtcNow;

        DocumentReference doc = await _libros.AddAsync(libro);
        return doc.Id;
    }

    // ✅ Listar libros con filtros
    public async Task<List<Libros>> ObtenerLibrosAsync(string categoria, string autor, string disponibilidad)
    {
        Query query = _libros;

        if (!string.IsNullOrEmpty(categoria))
            query = query.WhereEqualTo("Categoria", categoria);

        if (!string.IsNullOrEmpty(autor))
            query = query.WhereEqualTo("Autor", autor);

        if (!string.IsNullOrEmpty(disponibilidad))
            query = query.WhereEqualTo("Estado", disponibilidad);

        var snapshot = await query.GetSnapshotAsync();
        return snapshot.Documents.Select(d => d.ConvertTo<Libros>()).ToList();
    }

    // ✅ Actualizar libro
    public async Task ActualizarLibroAsync(string id, Libros libroActualizado)
    {
        var doc = await _libros.Document(id).GetSnapshotAsync();
        if (!doc.Exists)
            throw new Exception("El libro no existe.");

        var libroActual = doc.ConvertTo<Libros>();

        // Validar reducción de copias
        int copiasPrestadas = libroActual.CopiasTotal - libroActual.CopiasDisponibles;

        if (libroActualizado.CopiasTotal < copiasPrestadas)
            throw new Exception("No se pueden eliminar copias que están prestadas.");

        await _libros.Document(id).SetAsync(libroActualizado, SetOptions.MergeAll);
    }

    // ✅ Eliminar libro
    public async Task EliminarLibroAsync(string id)
    {
        // Validar préstamos activos
        var prestamosActivos = await _prestamos
            .WhereEqualTo("LibroId", id)
            .WhereEqualTo("Estado", "activo")
            .GetSnapshotAsync();

        if (prestamosActivos.Documents.Count > 0)
            throw new Exception("No se puede eliminar un libro con préstamos activos.");

        // Validar reservas pendientes
        var reservasPendientes = await _reservas
            .WhereEqualTo("LibroId", id)
            .WhereEqualTo("Estado", "pendiente")
            .GetSnapshotAsync();

        if (reservasPendientes.Documents.Count > 0)
            throw new Exception("No se puede eliminar un libro con reservas pendientes.");

        await _libros.Document(id).DeleteAsync();
    }
}
