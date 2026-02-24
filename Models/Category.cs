using System.Collections.Generic;
using s.Models;

namespace s.Models
{
    public class Category
    {
        public int Id { get; set; }
        public string Name { get; set; } // Например: "Пицца"

        // Связь 1:N (В одной категории много блюд)
        public List<Dish> Dishes { get; set; } = new();
    }
}