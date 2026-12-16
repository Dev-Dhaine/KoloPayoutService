namespace KoloPayoutService.Exceptions;

public class AppException(string message, int status) : Exception(message)
{
    public int Status { get; } = status;
}
