using KoloPayoutService.Dtos;

namespace KoloPayoutService.Contracts;

public interface IAuthenticationService
{
    Task<AuthenticationResponse> LoginAsync(AuthenticationRequest request, CancellationToken ct);

}
