namespace KoloPayoutService.Dtos;

public record BankAccountDto(Guid Id, string BankCode, string MaskedAccountNumber, string AccountName);

