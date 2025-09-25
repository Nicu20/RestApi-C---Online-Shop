namespace MagazinOnline.Entity;

public class Comanda
{
    public int Id { get; set; }
    
    public ShoppingCart ShoppingCart { get; set; }
    public int ShoppingCartId { get; set; }
    public User UserId { get; set; }
    public DateTime Date { get; set; }
    public string Status { get; set; }
}