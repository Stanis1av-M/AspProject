namespace s.Models
{
    public class Ingridient
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;

        // Связь с таблицей DishIngridient
        public List<DishIngridient> DishIngridients { get; set; } = new();
    }
}