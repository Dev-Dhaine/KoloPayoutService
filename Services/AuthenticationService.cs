using KoloPayoutService.Dtos;
using KoloPayoutService.Contracts;
using KoloPayoutService.Data;
using KoloPayoutService.Exceptions; 
using Microsoft.EntityFrameworkCore;

namespace KoloPayoutService.Services;

public class AuthenticationService(AppDbContext db, TokenService tokenService) : IAuthenticationService
{
    public async Task<AuthenticationResponse> LoginAsync(AuthenticationRequest request, CancellationToken ct)
    {
        var email = request.Email.Trim().ToLowerInvariant();
        var merchant = await db.Merchants.FirstOrDefaultAsync(m => m.Email == email, ct);
        if (merchant is null || !BCrypt.Net.BCrypt.Verify(request.Password, merchant.PasswordHash))
        {
            throw new UnauthorizedException("Invalid email or password");
        }
        var token = tokenService.GenerateToken(merchant.Email, merchant.Id);
        return new AuthenticationResponse(token, merchant.Id, merchant.Email);
    }
}
