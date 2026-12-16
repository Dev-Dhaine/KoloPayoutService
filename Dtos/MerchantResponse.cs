using KoloPayoutService.Models;

namespace KoloPayoutService.Dtos;

public record MerchantResponse(Guid Id, string Name, string Email, string Status, DateTimeOffset CreatedAt);

public static class Mappings
{
    public static MerchantResponse ToDto(this Merchant m) =>
        new(m.Id, m.Name, m.Email, m.Status.ToString(), m.CreatedAt);
}

