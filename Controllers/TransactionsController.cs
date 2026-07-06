using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using FinanceApp.Data;
using FinanceApp.Models;

namespace FinanceApp.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class TransactionsController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public TransactionsController(ApplicationDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var transactions = await _context.Transactions
                .Include("ExpenseItem.Category")
                .OrderByDescending(t => t.TransactionDate)
                .ToListAsync();
            return Ok(transactions);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> Get(int id)
        {
            var transaction = await _context.Transactions
                .Include("ExpenseItem.Category")
                .FirstOrDefaultAsync(t => t.Id == id);
                
            if (transaction == null)
                return NotFound($"Транзакция с ID {id} не найдена.");
                
            return Ok(transaction);
        }

        [HttpGet("date")]
        public async Task<IActionResult> GetByDate([FromQuery] DateOnly date)
        {
            var transactions = await _context.Transactions
                .Include("ExpenseItem")
                .Where(t => t.TransactionDate == date)
                .OrderBy(t => t.TransactionDate)
                .ToListAsync();
            return Ok(transactions);
        }

        [HttpGet("month")]
        public async Task<IActionResult> GetByMonth([FromQuery] int year, [FromQuery] int month)
        {
            var startDate = new DateOnly(year, month, 1);
            var endDate = startDate.AddMonths(1).AddDays(-1);

            var transactions = await _context.Transactions
                .Include("ExpenseItem")
                .Where(t => t.TransactionDate >= startDate && t.TransactionDate <= endDate)
                .OrderBy(t => t.TransactionDate)
                .ToListAsync();
            return Ok(transactions);
        }

        [HttpPost]
        public async Task<IActionResult> Post([FromBody] Transaction transaction)
        {
            if (transaction.Amount <= 0)
                return BadRequest("Сумма должна быть положительным числом.");

            var expenseItem = await _context.ExpenseItems.FindAsync(transaction.ExpenseItemId);
            if (expenseItem == null)
                return BadRequest($"Статья с ID {transaction.ExpenseItemId} не найдена.");

            if (!expenseItem.IsActive)
                return BadRequest("Нельзя выбрать неактивную статью расходов.");

            var dailyTotal = await _context.Transactions
                .Where(t => t.TransactionDate == transaction.TransactionDate)
                .SumAsync(t => t.Amount);

            if (dailyTotal + transaction.Amount > 1000000)
                return BadRequest("Превышен лимит трат за день (1 000 000 руб).");

            transaction.CreatedAt = DateTime.UtcNow;
            await _context.Transactions.AddAsync(transaction);
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(Get), new { id = transaction.Id }, transaction);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Put(int id, [FromBody] Transaction updatedTransaction)
        {
            var transaction = await _context.Transactions.FindAsync(id);
            if (transaction == null)
                return NotFound($"Транзакция с ID {id} не найдена.");

            if (transaction.ExpenseItemId != updatedTransaction.ExpenseItemId)
            {
                var oldItem = await _context.ExpenseItems.FindAsync(transaction.ExpenseItemId);
                if (oldItem != null && !oldItem.IsActive)
                    return BadRequest("Нельзя изменить статью, так как она стала неактивной.");
            }

            var oldAmount = transaction.Amount;
            transaction.TransactionDate = updatedTransaction.TransactionDate;
            transaction.Amount = updatedTransaction.Amount;
            transaction.Comment = updatedTransaction.Comment;
            transaction.ExpenseItemId = updatedTransaction.ExpenseItemId;

            var dailyTotal = await _context.Transactions
                .Where(t => t.TransactionDate == transaction.TransactionDate)
                .SumAsync(t => t.Amount);

            if (dailyTotal - oldAmount + transaction.Amount > 1000000)
                return BadRequest("Превышен лимит трат за день (1 000 000 руб).");

            await _context.SaveChangesAsync();
            return Ok(transaction);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var transaction = await _context.Transactions.FindAsync(id);
            if (transaction == null)
                return NotFound($"Транзакция с ID {id} не найдена.");

            _context.Transactions.Remove(transaction);
            await _context.SaveChangesAsync();
            return NoContent();
        }

        [HttpGet("daily-summary")]
        public async Task<IActionResult> GetDailySummary([FromQuery] DateOnly date)
        {
            var total = await _context.Transactions
                .Where(t => t.TransactionDate == date)
                .SumAsync(t => t.Amount);

            string stickerColor = total switch
            {
                < 500 => "green",
                >= 500 and <= 2000 => "yellow",
                > 2000 => "red"
            };

            return Ok(new
            {
                date = date,
                totalAmount = total,
                stickerColor = stickerColor
            });
        }
    }
}