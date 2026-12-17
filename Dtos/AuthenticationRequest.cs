using System;

namespace KoloPayoutService.Dtos;

public record AuthenticationRequest(string Email, string Password);
