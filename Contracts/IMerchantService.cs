using KoloPayoutService.Dtos;

namespace KoloPayoutService.Contracts;

public interface IMerchantService
{
    Task<MerchantResponse> CreateAsync(MerchantRequest request, string actor, CancellationToken ct);
    Task<MerchantResponse> GetAsync(Guid id, CancellationToken ct);

    Task<List<MerchantResponse>> ListAsync(CancellationToken ct);
    Task<MerchantResponse> UpdateAsync(Guid id, MerchantRequest request, string actor, CancellationToken ct);

    Task DeleteAsync(Guid id, string actor, CancellationToken ct);
    Task<MerchantResponse> AddBankAccountAsync(Guid merchantId, BankAccountRequest request, string actor, CancellationToken ct);
}
