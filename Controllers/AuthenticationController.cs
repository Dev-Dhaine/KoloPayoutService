using KoloPayoutService.Dtos;
using KoloPayoutService.Contracts;
using Microsoft.AspNetCore.Mvc;


namespace KoloPayoutService.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthenticationController(IAuthenticationService authService) : ControllerBase
    {
    
    [HttpPost("token")]
    public async Task<IActionResult> Token(AuthenticationRequest request)
    {
        var authResponse = await authService.LoginAsync(request, CancellationToken.None);
        return Ok(authResponse);
    }

    }
}
