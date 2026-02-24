using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using s.Models; // Используем пространство имен твоего проекта

namespace s.Data
{
    // Наследуемся от IdentityDbContext для работы авторизации
    // Если ты еще не создал ApplicationUser, пока напиши просто IdentityUser
    public class ApplicationDbContext : IdentityDbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        // Твои таблицы из папки Models
        public DbSet<Dish> Dishes { get; set; }
        public DbSet<Category> Categories { get; set; }
        public DbSet<Ingridient> Ingridients { get; set; } // Как у тебя в скриншоте
        public DbSet<DishIngridient> DishIngridients { get; set; } // Как у тебя в скриншоте
        public DbSet<Review> Reviews { get; set; }

        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);

            // Настройка составного ключа для таблицы связи
            builder.Entity<DishIngridient>()
                .HasKey(di => new { di.DishId, di.IngridientId });
        }
    }
}