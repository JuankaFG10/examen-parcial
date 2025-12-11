using Google.Cloud.Firestore;

namespace Examen_Parcial.Models;

[FirestoreData(UnknownPropertyHandling = UnknownPropertyHandling.Ignore)]
public class Libros
{
    [FirestoreProperty] public string Titulo { get; set; }
    [FirestoreProperty] public string Autor { get; set; }
    [FirestoreProperty] public string Isbn { get; set; }
    [FirestoreProperty] public string Categoria { get; set; }
    [FirestoreProperty] public string Editorial { get; set; }
    [FirestoreProperty] public int AñoPublicacion { get; set; }
    [FirestoreProperty] public int CopiasDisponibles { get; set; }
    [FirestoreProperty] public int CopiasTotal { get; set; }
    [FirestoreProperty] public string Ubicacion { get; set; }
    [FirestoreProperty] public string Estado { get; set; }
    [FirestoreProperty] public string Descripcion { get; set; }
    [FirestoreProperty] public DateTime FechaIngreso { get; set; }

    public Libros() {}
}