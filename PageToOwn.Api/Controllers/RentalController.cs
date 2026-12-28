using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PageToOwn.Api.Data;
using PageToOwn.Api.Models;
using PageToOwn.Api.Services;
using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;

namespace PageToOwn.Api.Controllers;

public record RentRequest(int BookId);

[ApiController]
[Authorize]
[Route("api/[controller]")]
public class RentalController(AppDbContext context) : ControllerBase
{
    private int UserId => int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

    [HttpPost]
    public async Task<IActionResult> Rent(RentRequest request)
    {
        await using var transaction = await context.Database.BeginTransactionAsync();
        var book = await context.Books.FromSql($"SELECT * FROM Books WITH (UPDLOCK, HOLDLOCK) WHERE Id = {request.BookId}").SingleOrDefaultAsync();

        if (book == null)
            return NotFound($"Book with Id {request.BookId} not found.");

        var copiesOut = await context.Rentals.CountAsync(r => r.BookId == request.BookId && r.ReturnedAt == null);

        if (copiesOut >= book.TotalCopies)
            return BadRequest($"All copies of '{book.Title}' are currently rented out.");

        var rental = new Rental
        {
            BookId = request.BookId,
            UserId = UserId,
            StartedAt = DateTime.UtcNow
        };

        context.Rentals.Add(rental);
        await context.SaveChangesAsync();
        await transaction.CommitAsync();
        return Ok(new { rental.Id });


    }

    [HttpGet]
    public async Task<IActionResult> Get()
    {
        var rentals = await context.Rentals.Include(r => r.Book).Include(r => r.User).Where(r => r.User.Id == UserId).ToListAsync();
        return Ok(rentals.Select(r =>
        {
            var response = RentalCharges.Calculate(r);
            return new { r.Id, r.BookId, r.Book?.Title, r.User?.Name, response.Days, response.Charge, owned = response.Charge >= r.Book?.Price, r.ReturnedAt };
        }));
    }

    [HttpPost("{id}/return")]
    public async Task<IActionResult> Return(int id)
    {
        var rental = await context.Rentals.FindAsync(id);
        if (rental == null || rental.UserId != UserId)
            return NotFound($"Rental with Id {id} not found.");
        if (rental.ReturnedAt != null)
            return BadRequest($"Rental with Id {id} has already been returned.");

        rental.ReturnedAt = DateTime.UtcNow;
        await context.SaveChangesAsync();

        return Ok(rental);
    }

}