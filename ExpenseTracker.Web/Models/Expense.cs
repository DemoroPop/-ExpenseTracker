using System.ComponentModel.DataAnnotations;
namespace ExpenseTracker.Web.Models

{
    public class Expense
    {
        public int Id { get; set; }
        [Required]
        public decimal Amount { get; set; }
        [Required]
        public DateTime Date { get; set; }
        [StringLength(500)]
        public string? Description { get; set; }
        
        public Category?  Category { get; set; }
        [Required]
        public int CategoryId {  get; set; }
        public string? UserId { get; set; }
    }
}
