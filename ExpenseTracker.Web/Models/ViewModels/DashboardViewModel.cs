namespace ExpenseTracker.Web.Models.ViewModels
{
    public class DashboardViewModel
    {
        public decimal Total { get; set; }
        public decimal MonthTotal { get; set; }
        public List<CategorySum> ByCategory  { get; set; } = new List<CategorySum>();
        public List<Expense> TopExpenses { get; set; } = new List<Expense>();
        public List<MonthlyExpense> MonthlyExpenses { get; set; } = new List<MonthlyExpense>();
    }
    public class CategorySum
    {
        public string Category { get; set; } = string.Empty;
        public decimal Total { get; set; }
    }
    public class MonthlyExpense
    {
        public int Year { get; set; }
        public int Month { get; set; }
        public decimal Total { get; set; }
    }
}
