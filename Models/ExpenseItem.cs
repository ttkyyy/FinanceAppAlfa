namespace FinanceApp.Models
{
    public class ExpenseItem
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public int CategoryId { get; set; }
        public bool IsActive { get; set; } = true;
        
        public Category? Category { get; set; }
        public ICollection<Transaction> Transactions { get; set; } = new List<Transaction>();
    }
}