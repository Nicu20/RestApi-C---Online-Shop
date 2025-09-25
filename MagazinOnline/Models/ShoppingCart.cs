using System.ComponentModel.DataAnnotations;

namespace MagazinOnline.Models
{
    public class ShoppingCart
    {
        public int Id { get; set; }
        
        [Required]
        public string CustomerId { get; set; }
        
        public ICollection<ShoppingCartItem> Items { get; set; }
        
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime? UpdatedAt { get; set; }
    }

    public class ShoppingCartItem
    {
        public int Id { get; set; }
        
        public int ShoppingCartId { get; set; }
        public ShoppingCart ShoppingCart { get; set; }
        
        public int ProductId { get; set; }
        public Product Product { get; set; }
        
        public int Quantity { get; set; }
        
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime? UpdatedAt { get; set; }
    }
} 