using Microsoft.AspNetCore.Mvc;
using MongoDB.Bson;
using BERNARDO_PEIPT2.Models;
using BERNARDO_PEIPT2.Services;
using BERNARDO_PEIPT2.ViewModels;

namespace BERNARDO_PEIPT2
{
    public class RestaurantController : Controller
    {
        private readonly IRestaurantService _restaurantService;

        public RestaurantController(IRestaurantService restaurantService)
        {
            _restaurantService = restaurantService;
        }

        public IActionResult Index()
        {
            var viewModel = new RestaurantListViewModel()
            {
                Restaurants = _restaurantService.GetAllRestaurants()
            };
            return View(viewModel);
        }

        public IActionResult Add()
        {
            var viewModel = new RestaurantAddViewModel()
            {
                Restaurant = new RestaurantModel()
            };
            return View(viewModel);
        }

        [HttpPost]
        public IActionResult Add(RestaurantAddViewModel viewModel)
        {
            if (ModelState.IsValid && viewModel.Restaurant != null)
            {
                _restaurantService.AddRestaurant(viewModel.Restaurant);
                return RedirectToAction("Index");
            }

            return View(viewModel);
        }
    }

    public interface IRestaurantService
    {
        object GetRestaurantById(ObjectId restaurantId);
    }
}