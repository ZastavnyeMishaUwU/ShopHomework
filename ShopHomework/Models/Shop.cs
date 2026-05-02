using System.ComponentModel.DataAnnotations;

namespace ShopHomework.Models
{
    public class Shop
    {
        [Required(ErrorMessage = "Введіть назву магазину")]
        public string Name { get; set; }

        [Required(ErrorMessage = "Введіть місто")]
        public string City { get; set; }
    }
}