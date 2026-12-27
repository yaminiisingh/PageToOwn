using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PageToOwn.Api.Data;
using PageToOwn.Api.Models;

namespace PageToOwn.Api.Controllers;

public record RentRequest(int BookId, string ReaderName);

[ApiController]
[Route("api/[controller]")]
public class RentalController(AppDbContext context) : ControllerBase
{
    [HttpPost]
    public async Task<IActionResult> Rent(RentRequest request)
    {
        if (await context.Books.AnyAsync(b => b.Id == request.BookId) == false)
            return NotFound($"Book with Id {request.BookId} not found.");

        var book = await context.Books.FindAsync(request.BookId);
        if (book == null)
            return NotFound($"Book with Id {request.BookId} not found.");

        var rentedCopies = await context.Rentals.CountAsync(r => r.BookId == request.BookId && r.ReturnedAt == null);
        if (rentedCopies >= book.TotalCopies)
            return BadRequest($"All copies of '{book.Title}' are currently rented out.");

        var name = request.ReaderName.Trim();

        var user = await context.Users.FirstOrDefaultAsync(u => u.Name == name) ?? new Users { Name = name };

        var rental = new Rental
        {
            BookId = request.BookId,
            User = user,
            StartedAt = DateTime.UtcNow
        };

        context.Rentals.Add(rental);
        await context.SaveChangesAsync();

        return Ok(rental);
    }

    [HttpGet]
    public async Task<IActionResult> Get()
    {
        var rentals = await context.Rentals.Include(r => r.Book).Include(r => r.User).ToListAsync();
        return Ok(rentals.Select(r =>
        {
            // a started day counts as a full day
            var days = Math.Max(1, (int)Math.Ceiling(((r.ReturnedAt ?? DateTime.UtcNow) - r.StartedAt).TotalDays));
            var charge = Math.Min(days * r.Book!.RentPerDay, r.Book.Price);
            return new { r.Id, r.Book.Title, r.User?.Name, days, charge, owned = charge >= r.Book.Price, r.ReturnedAt };
        }));
    }

    [HttpPost("{id}/return")]
    public async Task<IActionResult> Return(int id)
    {
        var rental = await context.Rentals.FindAsync(id);
        if (rental == null)
            return NotFound($"Rental with Id {id} not found.");
        if (rental.ReturnedAt != null)
            return BadRequest($"Rental with Id {id} has already been returned.");

        rental.ReturnedAt = DateTime.UtcNow;
        await context.SaveChangesAsync();

        return Ok(rental);
    }

}