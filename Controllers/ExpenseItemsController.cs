using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using FinanceApp.Data;
using FinanceApp.Models;

namespace FinanceApp.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ExpenseItemsController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public ExpenseItemsController(ApplicationDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var items = await _context.ExpenseItems
                .Include(e => e.Category)
                .ToListAsync();
            return Ok(items);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> Get(int id)
        {
            var item = await _context.ExpenseItems
                .Include(e => e.Category)
                .FirstOrDefaultAsync(e => e.Id == id);
                
            if (item == null)
                return NotFound($"Статья с ID {id} не найдена.");
                
            return Ok(item);
        }

        [HttpPost]
        public async Task<IActionResult> Post([FromBody] ExpenseItem item)
        {
            if (string.IsNullOrEmpty(item.Name))
                return BadRequest("Название статьи обязательно.");

            var category = await _context.Categories.FindAsync(item.CategoryId);
            if (category == null)
                return BadRequest($"Категория с ID {item.CategoryId} не найдена.");

            await _context.ExpenseItems.AddAsync(item);
            await _context.SaveChangesAsync();
            
            return CreatedAtAction(nameof(Get), new { id = item.Id }, item);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Put(int id, [FromBody] ExpenseItem updatedItem)
        {
            if (string.IsNullOrEmpty(updatedItem.Name))
                return BadRequest("Название статьи обязательно.");

            var item = await _context.ExpenseItems.FindAsync(id);
            if (item == null)
                return NotFound($"Статья с ID {id} не найдена.");

            var category = await _context.Categories.FindAsync(updatedItem.CategoryId);
            if (category == null)
                return BadRequest($"Категория с ID {updatedItem.CategoryId} не найдена.");

            item.Name = updatedItem.Name;
            item.CategoryId = updatedItem.CategoryId;
            item.IsActive = updatedItem.IsActive;

            await _context.SaveChangesAsync();
            return Ok(item);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var item = await _context.ExpenseItems.FindAsync(id);
            if (item == null)
                return NotFound($"Статья с ID {id} не найдена.");

            _context.ExpenseItems.Remove(item);
            await _context.SaveChangesAsync();
            return NoContent();
        }
    }
}