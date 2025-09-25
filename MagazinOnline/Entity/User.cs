namespace MagazinOnline.Entity;

public class User
{
    public int Id { get; set; }
    public Comanda Comanda { get; set; }
    public int CategoryId { get; set; }
    public string Username { get; set; }
    public string Email { get; set; }
}