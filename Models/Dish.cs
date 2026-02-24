using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace s.Models
{
    public class Dish
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Введите название блюда")]
        public string Name { get; set; }

        public string Description { get; set; }

        public string ImagePath { get; set; }

        [Range(0, 100000)]
        public decimal Price { get; set; }

        public int CategoryId { get; set; }
        public Category Category { get; set; }

        // ИСПРАВЛЕНО: была буква 'e', теперь 'i', чтобы совпадало с твоим файлом DishIngridient.cs
        public List<DishIngridient> DishIngridients { get; set; } = new();

        public List<Review> Reviews { get; set; } = new();
    }
}