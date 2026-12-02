using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ProductStoreAPI.Data;
using ProductStoreAPI.Models;
using ProductStoreAPI.Services;

namespace ProductStoreAPI.Controllers
{
    // REST API for products (SMT Lab 10).
    // Route: api/products  -  full CRUD with photo upload, data in SQL Server
    // through Entity Framework Core.
    [Route("api/[controller]")]
    [ApiController]
    public class ProductsController : ControllerBase
    {
        private readonly StoreDbContext _context;
        private readonly ImageStorageService _imageService;

        public ProductsController(StoreDbContext context, ImageStorageService imageService)
        {
            _context = context;
            _imageService = imageService;
        }

        // GET: api/products
        // GET: api/products?search=mouse
        [HttpGet]
        public async Task<ActionResult<List<Product>>> GetProducts([FromQuery] string? search)
        {
            IQueryable<Product> query = _context.Products;
            if (!string.IsNullOrWhiteSpace(search))
            {
                query = query.Where(p => p.Title.Contains(search));
            }
            List<Product> products = await query.OrderByDescending(p => p.Id).ToListAsync();
            return Ok(products);
        }

        // GET: api/products/5
        [HttpGet("{id}")]
        public async Task<ActionResult<Product>> GetProduct(int id)
        {
            Product? product = await _context.Products.FindAsync(id);
            if (product == null)
            {
                return NotFound(new { message = "Product not found." });
            }
            return Ok(product);
        }

        // POST: api/products   (form data, photo is required)
        [HttpPost]
        public async Task<ActionResult<Product>> CreateProduct([FromForm] CreateProductRequest request)
        {
            string? imageError = _imageService.Validate(request.Image);
            if (imageError != null)
            {
                return BadRequest(new { message = imageError });
            }

            var product = new Product
            {
                Title = request.Title,
                Brand = request.Brand,
                Description = request.Description,
                Price = request.Price,
                Quantity = request.Quantity,
                Status = request.Status,
                ImagePath = await _imageService.SaveAsync(request.Image!)
            };

            _context.Products.Add(product);
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(GetProduct), new { id = product.Id }, product);
        }

        // PUT: api/products/5   (form data, photo is optional)
        [HttpPut("{id}")]
        public async Task<ActionResult<Product>> UpdateProduct(int id, [FromForm] UpdateProductRequest request)
        {
            Product? product = await _context.Products.FindAsync(id);
            if (product == null)
            {
                return NotFound(new { message = "Product not found." });
            }

            if (request.Image != null && request.Image.Length > 0)
            {
                string? imageError = _imageService.Validate(request.Image);
                if (imageError != null)
                {
                    return BadRequest(new { message = imageError });
                }
                string oldPath = product.ImagePath;
                product.ImagePath = await _imageService.SaveAsync(request.Image);
                _imageService.Delete(oldPath);
            }

            product.Title = request.Title;
            product.Brand = request.Brand;
            product.Description = request.Description;
            product.Price = request.Price;
            product.Quantity = request.Quantity;
            product.Status = request.Status;

            await _context.SaveChangesAsync();
            return Ok(product);
        }

        // DELETE: api/products/5   (also deletes the photo file)
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteProduct(int id)
        {
            Product? product = await _context.Products.FindAsync(id);
            if (product == null)
            {
                return NotFound(new { message = "Product not found." });
            }

            _imageService.Delete(product.ImagePath);
            _context.Products.Remove(product);
            await _context.SaveChangesAsync();

            return NoContent();
        }
    }
}
