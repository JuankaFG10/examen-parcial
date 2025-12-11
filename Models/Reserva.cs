using Google.Cloud.Firestore;

namespace Examen_Parcial.Models;

[FirestoreData(UnknownPropertyHandling = UnknownPropertyHandling.Ignore)]
public class Reserva
{
    [FirestoreProperty] public string UsuarioId { get; set; }
    [FirestoreProperty] public string LibroId { get; set; }
    [FirestoreProperty] public DateTime FechaReserva { get; set; }
    [FirestoreProperty] public string Estado { get; set; } // pendiente, notificada, completada, cancelada
    [FirestoreProperty] public DateTime? FechaNotificacion { get; set; }
    [FirestoreProperty] public DateTime? FechaExpiracion { get; set; }
    [FirestoreProperty] public int Prioridad { get; set; }

    public Reserva() {}
}