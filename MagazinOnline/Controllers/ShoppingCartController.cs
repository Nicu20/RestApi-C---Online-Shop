using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MagazinOnline.Models;
using System.ComponentModel.DataAnnotations;
using System.Security.Claims;
using MagazinOnline;
using Microsoft.Extensions.Logging;

namespace MagazinOnline.Controllers
{
    [Authorize]
    [ApiController]
    [Route("api/[controller]")]
    public class ShoppingCartController : ControllerBase
    {
        private readonly ApplicationDbContext _context;
        private readonly ILogger<ShoppingCartController> _logger;

        public ShoppingCartController(ApplicationDbContext context, ILogger<ShoppingCartController> logger)
        {
            _context = context;
            _logger = logger;
        }

        [HttpGet("{customerId}")]
        public async Task<ActionResult<ShoppingCart>> GetCart(string customerId)
        {
            var currentUserId = User.Claims
                .Where(c => c.Type == "http://schemas.xmlsoap.org/ws/2005/05/identity/claims/nameidentifier")
                .Select(c => c.Value)
                .LastOrDefault();

            if (currentUserId != customerId)
            {
                return Forbid();
            }

            var cart = await _context.ShoppingCarts
                .Include(c => c.Items)
                .ThenInclude(i => i.Product)
                .FirstOrDefaultAsync(c => c.CustomerId == customerId);

            if (cart == null)
            {
                return NotFound();
            }

            return cart;
        }

        [HttpPost("{customerId}/add")]
        public async Task<IActionResult> AddToCart(string customerId, [FromBody] AddToCartRequest request)
        {
            _logger.LogInformation("=== Starting AddToCart ===");
            _logger.LogInformation($"Customer ID from URL: {customerId}");
            
            _logger.LogInformation("All claims from token:");
            foreach (var claim in User.Claims)
            {
                _logger.LogInformation($"Claim Type: {claim.Type}, Value: {claim.Value}");
            }

            var currentUserId = User.Claims
                .Where(c => c.Type == "http://schemas.xmlsoap.org/ws/2005/05/identity/claims/nameidentifier")
                .Select(c => c.Value)
                .LastOrDefault();

            _logger.LogInformation($"Current User ID from token: {currentUserId}");
            
            if (string.IsNullOrEmpty(currentUserId))
            {
                _logger.LogError("NameIdentifier claim is missing from token");
                return Forbid();
            }

            if (currentUserId != customerId)
            {
                _logger.LogWarning($"ID mismatch - Token ID: {currentUserId}, URL ID: {customerId}");
                return Forbid();
            }

            _logger.LogInformation("ID verification passed, proceeding with cart operations");

            var product = await _context.Products.FindAsync(request.ProductId);
            if (product == null)
            {
                _logger.LogWarning($"Product not found with ID: {request.ProductId}");
                return NotFound("Product not found");
            }

            if (product.StockQuantity < request.Quantity)
            {
                _logger.LogWarning($"Not enough stock for product {product.Name}. Requested: {request.Quantity}, Available: {product.StockQuantity}");
                return BadRequest("Not enough stock available");
            }

            var cart = await _context.ShoppingCarts
                .Include(c => c.Items)
                .FirstOrDefaultAsync(c => c.CustomerId == customerId);

            if (cart == null)
            {
                _logger.LogInformation($"Creating new cart for customer: {customerId}");
                cart = new ShoppingCart 
                { 
                    CustomerId = customerId,
                    Items = new List<ShoppingCartItem>()
                };
                _context.ShoppingCarts.Add(cart);
            }

            var existingItem = cart.Items?.FirstOrDefault(i => i.ProductId == request.ProductId);
            if (existingItem != null)
            {
                if (product.StockQuantity < existingItem.Quantity + request.Quantity)
                {
                    _logger.LogWarning($"Not enough stock for product {product.Name}. Current in cart: {existingItem.Quantity}, Requested: {request.Quantity}, Available: {product.StockQuantity}");
                    return BadRequest("Not enough stock available");
                }
                existingItem.Quantity += request.Quantity;
                existingItem.UpdatedAt = DateTime.UtcNow;
                _logger.LogInformation($"Updated quantity for product {product.Name} in cart. New quantity: {existingItem.Quantity}");
            }
            else
            {
                cart.Items.Add(new ShoppingCartItem
                {
                    ProductId = request.ProductId,
                    Quantity = request.Quantity,
                    CreatedAt = DateTime.UtcNow,
                    UpdatedAt = DateTime.UtcNow
                });
                _logger.LogInformation($"Added new item to cart: Product {product.Name}, Quantity: {request.Quantity}");
            }

            await _context.SaveChangesAsync();
            _logger.LogInformation("=== AddToCart completed successfully ===");
            return Ok();
        }

        [HttpPost("{customerId}/remove")]
        public async Task<IActionResult> RemoveFromCart(string customerId, [FromBody] RemoveFromCartRequest request)
        {
            var currentUserId = User.Claims
                .Where(c => c.Type == "http://schemas.xmlsoap.org/ws/2005/05/identity/claims/nameidentifier")
                .Select(c => c.Value)
                .LastOrDefault();

            if (currentUserId != customerId)
            {
                return Forbid();
            }

            var cart = await _context.ShoppingCarts
                .Include(c => c.Items)
                .FirstOrDefaultAsync(c => c.CustomerId == customerId);

            if (cart == null)
            {
                return NotFound();
            }

            var item = cart.Items.FirstOrDefault(i => i.ProductId == request.ProductId);
            if (item == null)
            {
                return NotFound();
            }

            if (request.Quantity >= item.Quantity)
            {
                _context.ShoppingCartItems.Remove(item);
            }
            else
            {
                item.Quantity -= request.Quantity;
                item.UpdatedAt = DateTime.UtcNow;
            }

            await _context.SaveChangesAsync();
            return Ok();
        }

        [HttpPost("{customerId}/checkout")]
        public async Task<ActionResult<Order>> Checkout(string customerId)
        {
            var currentUserId = User.Claims
                .Where(c => c.Type == "http://schemas.xmlsoap.org/ws/2005/05/identity/claims/nameidentifier")
                .Select(c => c.Value)
                .LastOrDefault();

            if (currentUserId != customerId)
            {
                return Forbid();
            }

            var cart = await _context.ShoppingCarts
                .Include(c => c.Items)
                .ThenInclude(i => i.Product)
                .FirstOrDefaultAsync(c => c.CustomerId == customerId);

            if (cart == null || !cart.Items.Any())
            {
                return BadRequest("Cart is empty");
            }

            // Verify stock for all items
            foreach (var item in cart.Items)
            {
                if (item.Product.StockQuantity < item.Quantity)
                {
                    return BadRequest($"Not enough stock for product {item.Product.Name}");
                }
            }

            var order = new Order
            {
                CustomerId = customerId,
                Status = OrderStatus.Pending,
                Items = cart.Items.Select(item => new OrderItem
                {
                    ProductId = item.ProductId,
                    Quantity = item.Quantity,
                    UnitPrice = item.Product.Price
                }).ToList()
            };

            order.TotalAmount = order.Items.Sum(item => item.UnitPrice * item.Quantity);

            // Update stock quantities
            foreach (var item in cart.Items)
            {
                item.Product.StockQuantity -= item.Quantity;
            }

            _context.Orders.Add(order);
            _context.ShoppingCarts.Remove(cart);
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(OrdersController.GetOrder), "Orders", new { id = order.Id }, order);
        }
    }

    public class AddToCartRequest
    {
        [Required]
        public int ProductId { get; set; }

        [Required]
        [Range(1, int.MaxValue, ErrorMessage = "Quantity must be at least 1")]
        public int Quantity { get; set; }
    }

    public class RemoveFromCartRequest
    {
        [Required]
        public int ProductId { get; set; }

        [Required]
        [Range(1, int.MaxValue, ErrorMessage = "Quantity must be at least 1")]
        public int Quantity { get; set; }
    }
} 