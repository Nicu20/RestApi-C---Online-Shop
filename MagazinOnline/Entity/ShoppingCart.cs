using System.Reflection;

namespace MagazinOnline.Entity;

public class ShoppingCart
{
    public int Id { get; set; }
    public Product Products { get; set; }
    public int ProductId { get; set; }
    public decimal TotalPrice => Products.Price;
    
    public User UserId { get; set; }
    
    public Comanda Comanda { get; set; }
    
}