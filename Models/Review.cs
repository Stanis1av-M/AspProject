namespace s.Models
{
    public class Review
    {
        public int Id { get; set; }
        public string Comment { get; set; } // Текст отзыва
        public int Rating { get; set; }    // Оценка (1-5)

        public int DishId { get; set; }
        public Dish Dish { get; set; }

        public string UserId { get; set; } // Ссылка на ID пользователя из AspNetUsers
    }
}