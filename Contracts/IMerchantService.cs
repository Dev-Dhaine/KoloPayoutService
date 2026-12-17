using KoloPayoutService.Dtos;

namespace KoloPayoutService.Contracts;

public interface IMerchantService
{
    Task<MerchantResponse> CreateAsync(MerchantRequest request, string actor, CancellationToken ct);
    Task<MerchantResponse> GetAsync(Guid id, CancellationToken ct);
}
