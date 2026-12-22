using KoloPayoutService.Dtos;
using Microsoft.AspNetCore.Mvc;
using KoloPayoutService.Contracts;
using Microsoft.AspNetCore.Authorization;

namespace KoloPayoutService.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class MerchantsController(IMerchantService merchantService) : ControllerBase
    {
        private string Actor => User.Identity?.Name ?? "unknown";

    [HttpGet("{id:guid}")]
    public async Task<ActionResult<MerchantResponse>> Get(Guid id, CancellationToken ct)
    {
        var merchant = await merchantService.GetAsync(id, ct);
        return Ok(merchant);
    }    

    [HttpPost]
    public async Task<ActionResult<MerchantResponse>> Create(MerchantRequest request, CancellationToken ct)
    {
        var merchant = await merchantService.CreateAsync(request, Actor, ct);
        return CreatedAtAction(nameof(Get), new { id = merchant.Id }, merchant);
    }

    [HttpGet]
    public async Task<ActionResult<List<MerchantResponse>>> List(CancellationToken ct)
    {
        var merchants = await merchantService.ListAsync(ct);
        return Ok(merchants);
    

    }

    [HttpPut("{id:guid}")]
    public async Task<ActionResult<MerchantResponse>> Update(Guid id, MerchantRequest request, CancellationToken ct)
    {
        var merchant = await merchantService.UpdateAsync(id, request, Actor, ct);
        return Ok(merchant);
    }

    [HttpDelete("{id:guid}")]
    public async Task<ActionResult> Delete(Guid id, CancellationToken ct)
    {
        await merchantService.DeleteAsync(id, Actor, ct);
        return NoContent();
    }

    [HttpPost("{merchantId:guid}/bank-accounts")]
    public async Task<ActionResult<MerchantResponse>> AddBankAccount(Guid merchantId, BankAccountRequest request, CancellationToken ct)
    {
        var merchant = await merchantService.AddBankAccountAsync(merchantId, request, Actor, ct);
        return Ok(merchant);
    }

    }
}
