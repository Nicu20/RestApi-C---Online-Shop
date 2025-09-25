using System.ComponentModel.DataAnnotations;

namespace MagazinOnline.Models
{
    public class Order
    {
        public int Id { get; set; }
        
        [Required]
        public string CustomerId { get; set; }
        
        public ICollection<OrderItem> Items { get; set; }
        
        public decimal TotalAmount { get; set; }
        
        public OrderStatus Status { get; set; }
        
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime? UpdatedAt { get; set; }
    }

    public class OrderItem
    {
        public int Id { get; set; }
        
        public int OrderId { get; set; }
        public Order Order { get; set; }
        
        public int ProductId { get; set; }
        public Product Product { get; set; }
        
        public int Quantity { get; set; }
        
        public decimal UnitPrice { get; set; }
        
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }

    public enum OrderStatus
    {
        Pending,
        Processing,
        Shipped,
        Delivered,
        Cancelled
    }
} 