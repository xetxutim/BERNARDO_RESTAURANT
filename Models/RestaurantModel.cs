using MongoDB.Bson;
using MongoDB.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;

namespace BERNARDO_PEIPT2.Models
{
    [Collection("restaurants")]
    public class RestaurantModel
    {
        public ObjectId Id { get; set; }

        [Required(ErrorMessage = "You must provide a name")]
        [Display(Name = "Name")]
        string? name { get; set; }

        [Required(ErrorMessage = "You must add a cuisine type")]
        [Display(Name = "Cuisine")]
        string? cuisine { get; set; }

        [Required(ErrorMessage = "You must add the borough of the restaurant")]
        string? borough { get; set; }
    }
}
