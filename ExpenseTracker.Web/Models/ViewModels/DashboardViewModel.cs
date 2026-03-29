namespace ExpenseTracker.Web.Models.ViewModels
{
    public class DashboardViewModel
    {
        public decimal Total { get; set; }
        public decimal MonthTotal { get; set; }
        public List<CategorySum> ByCategory  { get; set; } = new List<CategorySum>();

        public List<int> Months { get; set; } = new List<int>();
        public List<decimal> MonthlyTotals { get; set; } = new List<decimal>();
        public List<Expense> TopExpenses { get; set; } = new List<Expense>();
    }
    public class CategorySum
    {
        public string  Category { get; set; }
        public decimal Total { get; set; }
    }
}
