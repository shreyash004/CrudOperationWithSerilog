using CrudOperationWithSerilog.Data;
using CrudOperationWithSerilog.Modules;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace CrudOperationWithSerilog.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProductController : ControllerBase
    {
        private readonly ApplicationDbContext _context;
        private readonly ILogger<ProductController> _logger;

        public ProductController(ApplicationDbContext context, ILogger<ProductController> logger)
        {
            _context = context;
            _logger = logger;
        }

        // GET: api/product
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            _logger.LogInformation("Fetching all products.");
            var products = await _context.products.ToListAsync();
            return Ok(products);
        }

        // GET: api/product/{id}
        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            _logger.LogInformation("Fetching product with ID {Id}.", id);
            var product = await _context.products.FindAsync(id);
            if (product == null)
            {
                _logger.LogWarning("Product with ID {Id} not found.", id);
                return NotFound();
            }
            return Ok(product);
        }

        // POST: api/product
        [HttpPost]
        public async Task<IActionResult> Create([FromBody] product product)
        {
            _logger.LogInformation("Creating a new product: {@Product}.", product);
            _context.products.Add(product);
            await _context.SaveChangesAsync();
            _logger.LogInformation("Product created with ID {Id}.", product.Id);
            return CreatedAtAction(nameof(GetById), new { id = product.Id }, product);
        }

        // PUT: api/product/{id}
        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, [FromBody] product updated)
        {
            _logger.LogInformation("Updating product with ID {Id}.", id);
            var product = await _context.products.FindAsync(id);
            if (product == null)
            {
                _logger.LogWarning("Product with ID {Id} not found for update.", id);
                return NotFound();
            }

            product.Name = updated.Name;
            product.Price = updated.Price;
            await _context.SaveChangesAsync();
            _logger.LogInformation("Product with ID {Id} updated successfully.", id);
            return Ok(product);
        }

        // DELETE: api/product/{id}
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            _logger.LogInformation("Deleting product with ID {Id}.", id);
            var product = await _context.products.FindAsync(id);
            if (product == null)
            {
                _logger.LogWarning("Product with ID {Id} not found for deletion.", id);
                return NotFound();
            }

            _context.products.Remove(product);
            await _context.SaveChangesAsync();
            _logger.LogInformation("Product with ID {Id} deleted successfully.", id);
            return NoContent();
        }
    }
}
