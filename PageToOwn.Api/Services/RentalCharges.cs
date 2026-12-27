using PageToOwn.Api.Models;
using PageToOwn.Api.Dtos;
namespace PageToOwn.Api.Services;

public static class RentalCharges
{
    public static RentalChargeResponse Calculate(Rental rental)
    {
        var days = Math.Max(1, (int)Math.Ceiling(((rental.ReturnedAt ?? DateTime.UtcNow) - rental.StartedAt).TotalDays));
        var charge = Math.Min(days * rental.Book!.RentPerDay, rental.Book.Price);
        return new RentalChargeResponse(rental.Id, rental.Book.Title, rental.User?.Name, days, charge, charge >= rental.Book.Price, rental.ReturnedAt);
    }
}