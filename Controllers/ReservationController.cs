using Microsoft.AspNetCore.Mvc;
using MongoDB.Bson;
using BERNARDO_PEIPT2.Models;
using BERNARDO_PEIPT2.Services;
using BERNARDO_PEIPT2.ViewModels;

namespace BERNARDO_PEIPT2
{
    public class ReservationController : Controller
    {
         private readonly IReservationService _reservationService;
        private readonly IRestaurantService _restaurantService;

        public ReservationController(IReservationService reservationService, IRestaurantService restaurantService)
        {
            _reservationService = reservationService;
            _restaurantService = restaurantService;
        }

        public IActionResult Index()
        {
            var viewModel = new ReservationListViewModel()
            {
                Reservations = _reservationService.GetAllReservations()
            };
            return View(viewModel);
        }

        public IActionResult Add(ObjectId restaurantId)
        {
            var selectedRestaurant = _restaurantService.GetRestaurantById(restaurantId);

            var viewModel = new ReservationAddViewModel()
            {
                Reservation = new Reservation()
                {
                    RestaurantId = selectedRestaurant.Id,
                    RestaurantName = selectedRestaurant.Name,
                    date = DateTime.UtcNow
                }
            };

            return View(viewModel);
        }

        [HttpPost]
        public IActionResult Add(ReservationAddViewModel viewModel)
        {
            if (ModelState.IsValid && viewModel.Reservation != null)
            {
                _reservationService.AddReservation(viewModel.Reservation);
                return RedirectToAction("Index");
            }

            return View(viewModel);
        }

        public IActionResult Edit(string id)
        {
            if (string.IsNullOrEmpty(id)) return NotFound();

            var reservation = _reservationService.GetReservationById(new ObjectId(id));
            return View(reservation);
        }

        [HttpPost]
        public IActionResult Edit(Reservation reservation)
        {
            if (reservation == null) return NotFound();

            _reservationService.EditReservation(reservation);
            return RedirectToAction("Index");
        }

        public IActionResult Delete(string id)
        {
            if (string.IsNullOrEmpty(id)) return NotFound();

            var reservation = _reservationService.GetReservationById(new ObjectId(id));
            return View(reservation);
        }

        [HttpPost]
        public IActionResult Delete(Reservation reservation)
        {
            if (reservation.Id == null) return BadRequest();

            _reservationService.DeleteReservation(reservation);
            return RedirectToAction("Index");
        }
    }

    internal interface IReservationService
    {
        void AddReservation(Reservation reservation);
        void DeleteReservation(Reservation reservation);
        void EditReservation(Reservation reservation);
        IEnumerable<Reservation> GetAllReservations();
        string? GetReservationById(ObjectId objectId);
    }
}