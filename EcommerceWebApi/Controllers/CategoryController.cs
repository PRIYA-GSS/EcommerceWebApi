using EcommerceWebApi.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using EcommerceWebApi.Model;
namespace EcommerceWebApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class CategoryController : ControllerBase
    {
        private readonly AppDbContext _context;
        public CategoryController(AppDbContext context)
        {
            _context = context;
        }
        //get
        [HttpGet]
        public async Task<IActionResult> GetAllAsync()
        {
            var categories = await _context.Categories.Include(c=>c.Products).ToListAsync();
            return Ok(categories);
        }
        [HttpGet("{id}", Name = "GetCategoryById")]

        public async Task<IActionResult> GetByIdAsync(int id)
        {
            var category = await _context.Categories.Include(c => c.Products).FirstOrDefaultAsync(c=>c.Id==id);
            if (category == null)
                return NotFound();
            return Ok(category);
        }
        [HttpPost]
        public async Task<IActionResult> CreateCategory([FromBody] Category category)
        {
            await _context.Categories.AddAsync(category);
            await _context.SaveChangesAsync();
            return CreatedAtRoute("GetCategoryById", new { id = category.Id }, category);

        }
        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id,[FromBody] Category category)
        {
            if(id!=category.Id)
            {
                return BadRequest();
            }
            _context.Entry(category).State=EntityState.Modified;
            await _context.SaveChangesAsync();
            return NoContent();

        }
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var category = await _context.Categories.Include(c => c.Products).FirstOrDefaultAsync(c => c.Id == id);
            if (category==null)
            {
                return NotFound();
            }
             _context.Categories.Remove(category);
            await _context.SaveChangesAsync();
            return NoContent();
        }
    }
}
