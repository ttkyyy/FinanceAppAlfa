using System.ComponentModel.DataAnnotations;

namespace FinanceApp.Models
{
    public class Transaction
    {
        public int Id { get; set; }
        public DateOnly TransactionDate { get; set; }
        public decimal Amount { get; set; }
        [MaxLength(500)]
        public string Comment { get; set; } = string.Empty;
        public int ExpenseItemId { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        
        public ExpenseItem? ExpenseItem { get; set; }
    }
}