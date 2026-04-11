using ExpenseTracker.Web.Data;
using ExpenseTracker.Web.Models;
using ExpenseTracker.Web.Models.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.SignalR;
using System.Linq;
using System.Security.Claims;

namespace ExpenseTracker.Web.Controllers
{
    public class DashboardController : Controller
    {
        private readonly AppDbContext _context;

        public DashboardController(AppDbContext context)
        {
            _context = context;
        }

        public IActionResult Index(DateTime? from, DateTime? to, string category, decimal? minAmount, decimal? maxAmount, string UserId)
        {
            DateTime now = DateTime.Now;
            DashboardViewModel model = new DashboardViewModel();
            var categories = _context.Expenses
            .Select(e => e.Category)
            .Distinct()
            .ToList();

            ViewBag.Categories = categories;
            ViewBag.SelectedCategory = category;

            IQueryable<Expense> expenses = _context.Expenses;
            string userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            expenses = expenses.Where(e => e.UserId == userId);

            if (from != null)
            {
                expenses = expenses.Where(e => e.Date >= from);
            }

            if (to != null)
            {
                expenses = expenses.Where(e => e.Date <= to);
            }
            if (!string.IsNullOrEmpty(category))
            {
                expenses = expenses.Where(e => e.Category.Name == category);
            }
            if (minAmount != null)
            {
                expenses = expenses.Where(e => e.Amount >= minAmount);
            }
            if (maxAmount != null)
            {
                expenses = expenses.Where(e => e.Amount <= maxAmount);
            }
            
            
            

            decimal total = expenses.Any() ? expenses.Sum(e => e.Amount) : 0;
            model.Total = total;

            decimal monthtotal = expenses
             .Where(e => e.Date.Month == now.Month && e.Date.Year == now.Year)
             .Select(e => e.Amount)
             .DefaultIfEmpty(0)
             .Sum();

            model.MonthTotal = monthtotal;

            model.ByCategory = expenses
                .GroupBy(e => e.Category.Name)
                .Select(g => new CategorySum
                {
                    Category = g.Key,
                    Total = g.Sum(x => x.Amount)
                })
                .ToList();

            var monthlyData = expenses
                .GroupBy(e => e.Date.Month)
                .Select(g => new
                {
                    Month = g.Key,
                    Total = g.Sum(x => x.Amount)
                })
                .OrderBy(x => x.Month)
                .ToList();

            model.Months = monthlyData.Select(x => x.Month).ToList();
            model.MonthlyTotals = monthlyData.Select(x => x.Total).ToList();
            
            model.TopExpenses = expenses
            .OrderByDescending(e => e.Amount)
            .Take(5)
            .ToList();
            return View(model);
        }
    }
}