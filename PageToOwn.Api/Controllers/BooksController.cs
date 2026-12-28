using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PageToOwn.Api.Data;
using PageToOwn.Api.Models;
using Microsoft.AspNetCore.Authorization;

namespace PageToOwn.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class BooksController(AppDbContext context) : ControllerBase
{

    [HttpGet]
    public async Task<IActionResult> Get()
    {
        var books = await context.Books
        .Select(b => new
        {
            b.Id,
            b.Title,
            b.Price,
            b.RentPerDay,
            b.TotalCopies,
            b.Author,
            b.Summary,
            b.Genre,
            IsAvailable = b.TotalCopies > context.Rentals.Count(r => r.BookId == b.Id && r.ReturnedAt == null)
        }).ToListAsync();

        return Ok(books);
    }

    [Authorize(Roles = "Admin")]
    [HttpPost]
    public async Task<IActionResult> Post(Book book)
    {
        if (string.IsNullOrWhiteSpace(book.Title) || book.Price <= 0 || book.RentPerDay <= 0)
            return BadRequest("Title, price and rent per day are required.");
        book.Id = 0; // Ensure the Id is set to 0 so that EF Core generates a new Id
        if (book.TotalCopies < 1) return BadRequest("Copies must be at least 1.");
        context.Books.Add(book);
        await context.SaveChangesAsync();
        return CreatedAtAction(nameof(Get), new { id = book.Id }, book);
    }
}
