using ExpenseTracker.Web.Models;
using System.ComponentModel.DataAnnotations;
namespace ExpenseTracker.Web.Models
{
    public class Category
    {
        public int Id { get; set; }
        [Required(ErrorMessage = "Category name is required.")]
        public string Name { get; set; } = string.Empty;
        public string? UserId { get; set; }
        public ICollection<Expense> Expenses { get; set; } = new List<Expense>();
    }
}

