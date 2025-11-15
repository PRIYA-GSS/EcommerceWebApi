using EcommerceWebApi.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using EcommerceWebApi.Model;
namespace EcommerceWebApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]

    public class ProductController : Controller
    {
        private readonly AppDbContext _context;
        public ProductController(AppDbContext context)
        {
            _context = context;
        }
        //get api/products
        [HttpGet]
        public async Task<IActionResult> GetAllAsync()
        {
            var products = await _context.Products.Include(p => p.Category).ToListAsync();
            return Ok(products);
        }
        //get api/products/{id}
        [HttpGet("{id}",Name="GetProductById")]
        public async Task<IActionResult> GetById(int id)
        {
            var product = await _context.Products.Include(p=>p.Category).FirstOrDefaultAsync(p=>p.Id==id);
            if (product == null)
                return NotFound();
            return Ok(product);
        }
        //Post api/Product
        [HttpPost]
        public async Task<IActionResult> CreateProductAsync([FromBody] Product product)
        {
            _context.Products.Add(product);
            await _context.SaveChangesAsync();
            return CreatedAtRoute("GetProductById",new { id = product.Id }, product);

        }
        //update by id
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateAsync(int id,[FromBody]Product product)
        {
            if (id != product.Id)
                return BadRequest();
            _context.Entry(product).State= EntityState.Modified;
            await _context.SaveChangesAsync();
            return NoContent();

        }
        //Delete api/products/{id}
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteAsync(int id)
        {
            var product = await _context.Products.FindAsync(id);
            if (product == null) return NotFound();

            _context.Products.Remove(product);
            await _context.SaveChangesAsync();
            return NoContent();
        }
    }
}
