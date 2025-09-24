using BERNARDO_PEIPT2.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Linq;

namespace BERNARDO_PEIPT2.Services
{
    public class ReservationService : ReservationService
    {
        private readonly RestaurantReservationDbContext _restaurantDbContext;

        public ReservationService(RestaurantReservationDbContext restaurantDbContext)
        {
            _restaurantDbContext = restaurantDbContext;
        }

        public void AddReservation(Reservation newReservation)
        {
            var bookedRestaurant = _restaurantDbContext.Restaurants
                .FirstOrDefault(c => c.Id == newReservation.RestaurantId);

            if (bookedRestaurant == null)
            {
                throw new ArgumentException("The restaurant to be reserved cannot be found.");
            }

            newReservation.RestaurantName = bookedRestaurant.Name;
            _restaurantDbContext.Reservations.Add(newReservation);
            _restaurantDbContext.SaveChanges();
        }

        public void DeleteReservation(Reservation reservation)
        {
            var reservationToDelete = _restaurantDbContext.Reservations
                .FirstOrDefault(b => b.Id == reservation.Id);

            if (reservationToDelete != null)
            {
                _restaurantDbContext.Reservations.Remove(reservationToDelete);
                _restaurantDbContext.SaveChanges();
            }
            else
            {
                throw new ArgumentException("The reservation to delete cannot be found.");
            }
        }

        public void EditReservation(Reservation updatedReservation)
        {
            var reservationToUpdate = _restaurantDbContext.Reservations
                .FirstOrDefault(b => b.Id == updatedReservation.Id);

            if (reservationToUpdate != null)
            {
                reservationToUpdate.Date = updatedReservation.Date;
                _restaurantDbContext.Reservations.Update(reservationToUpdate);
                _restaurantDbContext.SaveChanges();
            }
            else
            {
                throw new ArgumentException("Reservation to be updated cannot be found");
            }
        }

        public IEnumerable<Reservation> GetAllReservations()
        {
            return _restaurantDbContext.Reservations
                .OrderBy(b => b.Date)
                .Take(20)
                .AsNoTracking()
                .AsEnumerable();
        }

        public Reservation? GetReservationById(Guid id) // Use Guid instead of ObjectId
        {
            return _restaurantDbContext.Reservations
                .AsNoTracking()
                .FirstOrDefault(b => b.Id == id);
        }
    }
}
