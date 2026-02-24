using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using s.Data;
using s.Models;

namespace s.Controllers
{
    [Authorize] // Пункт 3: Доступ только авторизованным
    public class DishesController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly IWebHostEnvironment _env; // Понадобится, чтобы найти папку wwwroot

        public DishesController(ApplicationDbContext context, IWebHostEnvironment env)
        {
            _context = context;
            _env = env;
        }

        // 1. Просмотр всех блюд (Поиск, Фильтр, Сортировка)
        public async Task<IActionResult> Index(string searchString, int? categoryId, string sortOrder)
        {
            var dishes = _context.Dishes.Include(d => d.Category).AsQueryable();

            // Поиск по имени
            if (!string.IsNullOrEmpty(searchString))
                dishes = dishes.Where(s => s.Name.Contains(searchString));

            // Фильтр по категории
            if (categoryId.HasValue)
                dishes = dishes.Where(x => x.CategoryId == categoryId);

            // Простая сортировка по цене
            ViewBag.PriceSort = sortOrder == "price_asc" ? "price_desc" : "price_asc";
            dishes = sortOrder == "price_asc" ? dishes.OrderBy(s => s.Price) : dishes.OrderByDescending(s => s.Price);

            ViewBag.Categories = new SelectList(_context.Categories, "Id", "Name");
            return View(await dishes.ToListAsync());
        }

        // 2. Страница создания (только Админ)
        [Authorize(Roles = "Admin")]
        public IActionResult Create()
        {
            ViewBag.CategoryId = new SelectList(_context.Categories, "Id", "Name");
            return View();
        }

        // 3. Сохранение блюда с картинкой (только Админ)
        [HttpPost]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Create(Dish dish, IFormFile imageFile)
        {
            // Упрощенная загрузка фото
            if (imageFile != null)
            {
                // Путь: wwwroot + /images/ + имя_файла
                string savePath = _env.WebRootPath + "/images/" + imageFile.FileName;

                // Сохраняем физически на диск
                using (var stream = new FileStream(savePath, FileMode.Create))
                {
                    await imageFile.CopyToAsync(stream);
                }

                // Записываем путь в базу для HTML
                dish.ImagePath = "/images/" + imageFile.FileName;
            }
            else
            {
                dish.ImagePath = "/images/default.jpg"; // если фото не загрузили
            }

            _context.Add(dish);
            await _context.SaveChangesAsync();
            return RedirectToAction("Index");
        }

        // Удаление (Пункт 3.b.vi)
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Delete(int id)
        {
            var dish = await _context.Dishes.FindAsync(id);
            if (dish != null)
            {
                _context.Dishes.Remove(dish);
                await _context.SaveChangesAsync();
            }
            return RedirectToAction("Index");
        }
    }
}