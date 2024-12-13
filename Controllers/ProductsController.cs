using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ShoppingCartAPI.Models;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace ShoppingCartAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProductsController : ControllerBase
    {
        private readonly ShoppingCartContext _context;

        public ProductsController(ShoppingCartContext context)
        {
            _context = context;
        }

        // GET: api/products
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Product>>> GetProducts()
        {
            // Retrieve all products including their categories
            return await _context.Products.Include(p => p.Category).ToListAsync();
        }

        // GET: api/products/5
        [HttpGet("{id}")]
        public async Task<ActionResult<Product>> GetProduct(int id)
        {
            // Find the product by its ID
            var product = await _context.Products.FindAsync(id);

            // If the product does not exist, return a 404 Not Found response
            if (product == null)
            {
                return NotFound();
            }

            // Return the product
            return product;
        }

        // POST: api/products
        [HttpPost]
        public async Task<ActionResult<Product>> CreateProduct([FromBody] Product product)
        {
            // Add the new product to the database
            _context.Products.Add(product);
            await _context.SaveChangesAsync();

            // Return the newly created product with a location header pointing to the created resource
            return CreatedAtAction(nameof(GetProduct), new { id = product.Id }, product);
        }

        // PUT: api/products/5
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateProduct(int id, [FromBody] Product product)
        {
            // If the ID in the URL does not match the ID in the product, return a BadRequest
            if (id != product.Id)
            {
                return BadRequest();
            }

            // Mark the product as modified
            _context.Entry(product).State = EntityState.Modified;

            try
            {
                // Save changes to the database
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                // If the product with the given ID does not exist, return a 404 Not Found response
                if (!ProductExists(id))
                {
                    return NotFound();
                }
                else
                {
                    throw;
                }
            }

            // Return a NoContent status code (204) indicating the update was successful but there is no content to return
            return NoContent();
        }

        // DELETE: api/products/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteProduct(int id)
        {
            // Find the product by ID
            var product = await _context.Products.FindAsync(id);
            if (product == null)
            {
                // If the product doesn't exist, return a 404 Not Found response
                return NotFound();
            }

            // Remove the product from the database
            _context.Products.Remove(product);
            await _context.SaveChangesAsync();

            // Return a NoContent status code (204) indicating the deletion was successful
            return NoContent();
        }

        private bool ProductExists(int id)
        {
            // Check if a product with the given ID exists in the database
            return _context.Products.Any(e => e.Id == id);
        }
    }
}
