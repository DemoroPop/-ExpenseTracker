using ExpenseTracker.Web.Data;
using ExpenseTracker.Web.Models;
using ExpenseTracker.Web.Models.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;

namespace ExpenseTracker.Web.Controllers
{
    public class CategoriesController : Controller
    {
        private readonly AppDbContext _context;
        public CategoriesController(AppDbContext context)
        {
            _context = context;
        }
        public IActionResult Create()
        {


            return View();
        }
        [HttpPost]
        public async Task<IActionResult> Create(Category category)
        {
            string userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            Console.WriteLine($"ModelState = {ModelState.IsValid}");

            try
            {
                category.UserId = userId;

                _context.Categories.Add(category);

                Console.WriteLine("Перед SaveChanges");

                await _context.SaveChangesAsync();

                Console.WriteLine("Після SaveChanges");

                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.ToString());
            }

            return View(category);
        }

        public async Task<IActionResult> Index()
        {
            string userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            IQueryable<Category> categories = _context.Categories;
            categories = categories.Where(c => c.UserId == userId);
            return View(await categories.ToListAsync());
        }

        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }
            string userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            IQueryable<Category> categories = _context.Categories;
            categories = categories.Where(c => c.UserId == userId);    
            var category = await categories.FirstOrDefaultAsync(c => c.Id == id);
            if (category == null)
            {
                return NotFound();
            }


            return View(category);

        }
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }
            string userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            IQueryable<Category> categories = _context.Categories;
            categories = categories.Where(c => c.UserId == userId);
            var category = await categories.FirstOrDefaultAsync(c => c.Id == id);
            if (category == null)
            {
                return NotFound();
            }


            return View(category);

        }
        [HttpPost]
        public async Task<IActionResult> Edit(int id, Category category)
        {
            if (id != category.Id)
            {
                return NotFound();
            }
            
            string userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            IQueryable<Category> categories = _context.Categories;
            categories = categories.Where(c => c.UserId == userId);
            var categoryFromDb = await categories.FirstOrDefaultAsync(c => c.Id == id);
            if (categoryFromDb == null) 
            {
                return NotFound();
            }
            categoryFromDb.Name = category.Name;
            await _context.SaveChangesAsync();
            
            

            return RedirectToAction("Index");
        }
        public async Task<IActionResult> Delete(int? id)
        {
            if(id == null)
            {
                return NotFound();
            }
            string userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            IQueryable<Category> categories = _context.Categories;
            categories = categories.Where(c => c.UserId == userId);
            var category = await categories.FirstOrDefaultAsync(c => c.Id == id);
            if(category == null)
            {
                return NotFound();
            }
            return View(category);

        }
        [HttpPost]
        public async Task<IActionResult> Delete(int id)
        {
            string userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var category = await _context.Categories.FirstOrDefaultAsync(c => c.Id == id && c.UserId == userId);
            if(category == null)
            {
                return NotFound();
            }
            _context.Categories.Remove(category);
             await _context.SaveChangesAsync();
             return RedirectToAction("Index");
        }
    }
}
