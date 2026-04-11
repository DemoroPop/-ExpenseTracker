using Microsoft.EntityFrameworkCore;
using ExpenseTracker.Web.Models;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;


namespace ExpenseTracker.Web.Data
{
    public class AppDbContext : IdentityDbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options)
            : base(options)
        {
        }

        public DbSet<Expense> Expenses { get; set; }
        public DbSet<Category> Categories { get; set; }
    }
}
