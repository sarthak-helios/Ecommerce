using Ecommerce.Data;
using Ecommerce.DTOs.ProductImages;
using Ecommerce.DTOs.Products;
using Ecommerce.DTOs.ProductVariations;
using Ecommerce.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Ecommerce.Controllers
{
    [Route("api/v1/[controller]")]
    [ApiController]
    [Authorize(Roles = "Admin")]
    public class ProductController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public ProductController(ApplicationDbContext context)
        {
            _context = context;
        }

        [HttpPost]
        public async Task<IActionResult> CreateProduct([FromBody] CreateProductRequest request)
        {
            var product = new Product
            {
                Name = request.Name,
                Description = request.Description,
                Price = request.Price,
                StockQuantity = request.StockQuantity,
                CategoryId = request.CategoryId,
                BrandId = request.BrandId
            };

            await _context.Products.AddAsync(product);
            await _context.SaveChangesAsync();

            return Ok(product);
        }

        [HttpGet]
        public async Task<IActionResult> GetAllProducts()
        {
            var products = await _context.Products.ToListAsync();
            return Ok(products);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetProductById(int id)
        {
            var product = await _context.Products.FindAsync(id);
            if (product == null)
            {
                return NotFound();
            }
            return Ok(product);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateProduct(int id, [FromBody] UpdateProductRequest request)
        {
            var product = await _context.Products.FindAsync(id);
            if (product == null)
            {
                return NotFound();
            }

            product.Name = request.Name;
            product.Description = request.Description;
            product.Price = request.Price;
            product.StockQuantity = request.StockQuantity;
            product.CategoryId = request.CategoryId;
            product.BrandId = request.BrandId;

            await _context.SaveChangesAsync();

            return Ok(product);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteProduct(int id)
        {
            var product = await _context.Products.FindAsync(id);
            if (product == null)
            {
                return NotFound();
            }

            _context.Products.Remove(product);
            await _context.SaveChangesAsync();

            return NoContent();
        }

        [HttpPost("{productId}/variations")]
        public async Task<IActionResult> CreateProductVariation(int productId, [FromBody] CreateProductVariationRequest request)
        {
            var product = await _context.Products.FindAsync(productId);
            if (product == null)
            {
                return NotFound();
            }

            var variation = new ProductVariation
            {
                ProductId = productId,
                Name = request.Name,
                Price = request.Price,
                StockQuantity = request.StockQuantity
            };

            await _context.ProductVariations.AddAsync(variation);
            await _context.SaveChangesAsync();

            return Ok(variation);
        }

        [HttpPut("variations/{variationId}")]
        public async Task<IActionResult> UpdateProductVariation(int variationId, [FromBody] UpdateProductVariationRequest request)
        {
            var variation = await _context.ProductVariations.FindAsync(variationId);
            if (variation == null)
            {
                return NotFound();
            }

            variation.Name = request.Name;
            variation.Price = request.Price;
            variation.StockQuantity = request.StockQuantity;

            await _context.SaveChangesAsync();

            return Ok(variation);
        }

        [HttpDelete("variations/{variationId}")]
        public async Task<IActionResult> DeleteProductVariation(int variationId)
        {
            var variation = await _context.ProductVariations.FindAsync(variationId);
            if (variation == null)
            {
                return NotFound();
            }

            _context.ProductVariations.Remove(variation);
            await _context.SaveChangesAsync();

            return NoContent();
        }

        [HttpPost("{productId}/images")]
        public async Task<IActionResult> CreateProductImage(int productId, [FromBody] CreateProductImageRequest request)
        {
            var product = await _context.Products.FindAsync(productId);
            if (product == null)
            {
                return NotFound();
            }

            var image = new ProductImage
            {
                ProductId = productId,
                ImageUrl = request.ImageUrl
            };

            await _context.ProductImages.AddAsync(image);
            await _context.SaveChangesAsync();

            return Ok(image);
        }

        [HttpDelete("images/{imageId}")]
        public async Task<IActionResult> DeleteProductImage(int imageId)
        {
            var image = await _context.ProductImages.FindAsync(imageId);
            if (image == null)
            {
                return NotFound();
            }

            _context.ProductImages.Remove(image);
            await _context.SaveChangesAsync();

            return NoContent();
        }
    }
}
