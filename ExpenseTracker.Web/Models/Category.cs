using ExpenseTracker.Web.Models;
namespace ExpenseTracker.Web.Models
{
    public class Category
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string UserId { get; set; }
        public ICollection<Expense> Expenses { get; set; }
    }
}

