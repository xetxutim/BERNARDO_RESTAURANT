using Microsoft.EntityFrameworkCore;
using MongoDB.Bson;
using MongoDB.Driver;
using BERNARDO_PEIPT2.Models;
using BERNARDO_PEIPT2.Services;

namespace RestReservation.Services
{
    public class RestaurantService : IRestaurantService
    {
        private readonly RestaurantReservationDbContext _restaurantDBContext;

        public RestaurantService(RestaurantReservationDbContext restaurantDBContext)
        {
            _restaurantDBContext = restaurantDBContext;
        }

        public void AddRestaurant(Restaurant restaurant)
        {
            _restaurantDBContext.Restaurants.Add(restaurant);
            _restaurantDBContext.ChangeTracker.DetectChanges();
            Console.WriteLine(_restaurantDBContext.ChangeTracker.DebugView.LongView);
            _restaurantDBContext.SaveChanges();
        }

        public void DeleteRestaurant(ObjectId restaurantId)
        {
            var restaurantToDelete = _restaurantDBContext.Restaurants.Where(c => c.Id == restaurantId).FirstOrDefault();
            if (restaurantToDelete != null)
            {
                _restaurantDBContext.Restaurants.Remove(restaurantToDelete);
                _restaurantDBContext.ChangeTracker.DetectChanges();
                Console.WriteLine(_restaurantDBContext.ChangeTracker.DebugView.LongView);
                _restaurantDBContext.SaveChanges();
            }
            else
            {
                throw new ArgumentException("The restaurant to delete cannot be found.");
            }
        }

        public void EditRestaurant(Restaurant restaurant)
        {
            var restaurantToUpdate = _restaurantDBContext.Restaurants.FirstOrDefault(c => c.Id == restaurant.Id);
            if (restaurantToUpdate != null)
            {
                restaurantToUpdate.name = restaurant.name;
                restaurantToUpdate.cuisine = restaurant.cuisine;
                restaurantToUpdate.borough = restaurant.borough;
                _restaurantDBContext.Restaurants.Update(restaurantToUpdate);
                _restaurantDBContext.ChangeTracker.DetectChanges();
                Console.WriteLine(_restaurantDBContext.ChangeTracker.DebugView.LongView);
                _restaurantDBContext.SaveChanges();
            }
            else
            {
                throw new ArgumentException("The restaurant to update cannot be found.");
            }
        }

        public IEnumerable<Restaurant> GetAllRestaurants()
        {
            return _restaurantDBContext.Restaurants.OrderByDescending(c => c.Id).Take(20).AsNoTracking().AsEnumerable<Restaurant>();
        }

        public Restaurant? GetRestaurantById(ObjectId id)
        {
            return _restaurantDBContext.Restaurants.FirstOrDefault(c => c.Id == id);
        }
    }

    public class Restaurant
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Borough { get; set; } = string.Empty;
    public string Cuisine { get; set; } = string.Empty;
}

    public interface IRestaurantService
    {
        void AddRestaurant(RestaurantModel restaurant);
        void DeleteRestaurant(int restaurantId);
        void EditRestaurant(RestaurantModel restaurant);
        IEnumerable<RestaurantModel> GetAllRestaurants();
        RestaurantModel? GetRestaurantById(int id);
    }
}
