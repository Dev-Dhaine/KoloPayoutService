namespace KoloPayoutService.Dtos;

public record class AuthenticationResponse(string Token, Guid MerchantId, string Email
);
