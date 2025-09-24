using MongoDB.Bson;
using BERNARDO_PEIPT2.Models;

namespace RestReservation.Services
{
    public interface IReservationService
    {
        IEnumerable<Reservation> GetAllReservations();

        Reservation? GetReservationById(ObjectId id);

        void AddReservation(Reservation newReservation);

        void EditReservation(Reservation updatedReservation);
        
        void DeleteReservation(Reservation reservationToDelete);
    }
}