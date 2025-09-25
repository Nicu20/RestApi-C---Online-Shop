using MagazinOnline.Models;

namespace MagazinOnline.Entity;

public class Product
{
    public int Id { get; set; }
    public string Name { get; set; }
    public decimal Price { get; set; }
    public int Stock { get; set; }
    public DateTime DateAdded { get; set; } = DateTime.Now;
    public Category Category { get; set; }
    public int CategoryId { get; set; }
}