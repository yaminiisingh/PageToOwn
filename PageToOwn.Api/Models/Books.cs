namespace PageToOwn.Api.Models;

public class Book
{
    public int Id { get; set; }
    public string Title { get; set; } = "";
    public string Author { get; set; } = "";
    public decimal Price { get; set; }
    public decimal RentPerDay { get; set; }
    public string? Summary { get; set; }
    public string? Genre { get; set; }
    public int TotalCopies { get; set; } = 1;

}