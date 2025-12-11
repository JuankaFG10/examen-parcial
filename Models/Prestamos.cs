using Google.Cloud.Firestore;

namespace Examen_Parcial.Models;

[FirestoreData(UnknownPropertyHandling = UnknownPropertyHandling.Ignore)]
public class Prestamo
{
    [FirestoreProperty] public string UsuarioId { get; set; }
    [FirestoreProperty] public string LibroId { get; set; }
    [FirestoreProperty] public DateTime FechaPrestamo { get; set; }
    [FirestoreProperty] public DateTime FechaDevolucionEsperada { get; set; }
    [FirestoreProperty] public DateTime? FechaDevolucionReal { get; set; }
    [FirestoreProperty] public int DiasRetraso { get; set; }
    [FirestoreProperty] public double MultaGenerada { get; set; }
    [FirestoreProperty] public string Estado { get; set; } // activo, devuelto, vencido
    [FirestoreProperty] public int Renovaciones { get; set; }

    public Prestamo() {}
}