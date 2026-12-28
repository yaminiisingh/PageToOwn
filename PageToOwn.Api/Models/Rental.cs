namespace PageToOwn.Api.Models;

public class Rental
{
    public int Id { get; set; }
    public int BookId { get; set; }
    public Book? Book { get; set; }

    public int UserId { get; set; }
    public Users? User { get; set; }
    public DateTime StartedAt { get; set; }
    public DateTime? ReturnedAt { get; set; }
}