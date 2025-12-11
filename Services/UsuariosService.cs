using Examen_Parcial.Models;
using Google.Cloud.Firestore;

public class UsuariosService
{
    private readonly CollectionReference _usuarios;
    private readonly CollectionReference _prestamos;
    private readonly CollectionReference _reservas;
    private readonly CollectionReference _libros;

    public UsuariosService(FirestoreDb db)
    {
        _usuarios = db.Collection("usuarios");
        _prestamos = db.Collection("prestamos");
        _reservas = db.Collection("reservas");
        _libros = db.Collection("libros");
    }
    
    // ✅ Cambiar rol
public async Task CambiarRolAsync(string adminId, string usuarioId, string nuevoRol)
{
    var rolesValidos = new[] { "usuario", "bibliotecario", "admin" };
    if (!rolesValidos.Contains(nuevoRol))
        throw new Exception("Rol inválido.");

    if (adminId == usuarioId)
        throw new Exception("No puedes cambiar tu propio rol.");

    var doc = await _usuarios.Document(usuarioId).GetSnapshotAsync();
    if (!doc.Exists)
        throw new Exception("El usuario no existe.");

    var usuario = doc.ConvertTo<Users>();
    usuario.Rol = nuevoRol;

    await _usuarios.Document(usuarioId).SetAsync(usuario, SetOptions.MergeAll);
}

// ✅ Gestionar multa
public async Task GestionarMultaAsync(string usuarioId, double monto)
{
    var doc = await _usuarios.Document(usuarioId).GetSnapshotAsync();
    if (!doc.Exists)
        throw new Exception("El usuario no existe.");

    var usuario = doc.ConvertTo<Users>();

    double nuevoTotal = usuario.Multas + monto;
    if (nuevoTotal < 0)
        throw new Exception("El monto total de multas no puede ser negativo.");

    usuario.Multas = nuevoTotal;

    await _usuarios.Document(usuarioId).SetAsync(usuario, SetOptions.MergeAll);
}

// ✅ Activar/desactivar usuario
public async Task ToggleEstadoAsync(string usuarioId)
{
    var doc = await _usuarios.Document(usuarioId).GetSnapshotAsync();
    if (!doc.Exists)
        throw new Exception("El usuario no existe.");

    var usuario = doc.ConvertTo<Users>();

    // Validar préstamos activos antes de desactivar
    if (usuario.Activo)
    {
        var prestamosActivos = await _prestamos
            .WhereEqualTo("UsuarioId", usuarioId)
            .WhereEqualTo("Estado", "activo")
            .GetSnapshotAsync();

        if (prestamosActivos.Documents.Count > 0)
            throw new Exception("No se puede desactivar un usuario con préstamos activos.");
    }

    usuario.Activo = !usuario.Activo;

    await _usuarios.Document(usuarioId).SetAsync(usuario, SetOptions.MergeAll);
}

// ✅ Estadísticas generales
public async Task<object> ObtenerEstadisticasAsync()
{
    var usuariosActivos = await _usuarios.WhereEqualTo("Activo", true).GetSnapshotAsync();
    var librosSnapshot = await _libros.GetSnapshotAsync();
    var prestamosActivos = await _prestamos.WhereEqualTo("Estado", "activo").GetSnapshotAsync();
    var prestamosVencidos = await _prestamos
        .WhereEqualTo("Estado", "activo")
        .WhereLessThan("FechaDevolucionEsperada", DateTime.UtcNow)
        .GetSnapshotAsync();
    var reservasPendientes = await _reservas.WhereEqualTo("Estado", "pendiente").GetSnapshotAsync();

    double totalMultas = 0;
    var usuariosSnapshot = await _usuarios.GetSnapshotAsync();
    foreach (var doc in usuariosSnapshot.Documents)
    {
        var u = doc.ConvertTo<Users>();
        totalMultas += u.Multas;
    }

    return new
    {
        UsuariosActivos = usuariosActivos.Documents.Count,
        LibrosCatalogo = librosSnapshot.Documents.Count,
        PrestamosActivos = prestamosActivos.Documents.Count,
        PrestamosVencidos = prestamosVencidos.Documents.Count,
        TotalMultasPendientes = totalMultas,
        ReservasPendientes = reservasPendientes.Documents.Count
    };
}

}