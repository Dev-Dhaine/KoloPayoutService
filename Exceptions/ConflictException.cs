using System;

namespace KoloPayoutService.Exceptions;

public class ConflictException(string message) : AppException(message, 409);
