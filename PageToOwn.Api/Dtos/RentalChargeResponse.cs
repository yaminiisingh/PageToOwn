namespace PageToOwn.Api.Dtos;

public record RentalChargeResponse(int Id, string Title, string? ReaderName, int Days, decimal Charge, bool Owned, DateTime? ReturnedAt);

