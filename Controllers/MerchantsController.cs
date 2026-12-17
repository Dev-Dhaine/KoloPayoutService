using KoloPayoutService.Dtos;
using Microsoft.AspNetCore.Mvc;
using KoloPayoutService.Contracts;
using Microsoft.AspNetCore.Authorization;

namespace KoloPayoutService.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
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
    

    }
}
