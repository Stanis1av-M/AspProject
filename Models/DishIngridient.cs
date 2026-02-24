namespace s.Models
{
    public class DishIngridient
    {
        public int DishId { get; set; }
        public Dish Dish { get; set; } = null!;

        public int IngridientId { get; set; }
        public Ingridient Ingridient { get; set; } = null!;

        public string Amount { get; set; } = string.Empty;
    }
}