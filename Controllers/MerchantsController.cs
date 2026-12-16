using KoloPayoutService.Data;
using KoloPayoutService.Dtos;
using KoloPayoutService.Models;
using KoloPayoutService.Services;
using KoloPayoutService.Exceptions;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Mvc;

namespace KoloPayoutService.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class MerchantsController(AppDbContext db, AuditService audit, ILogger<MerchantsController> logger) : ControllerBase
    {
        private string Actor => User.Identity?.Name ?? "unknown";

    [HttpGet("{id:guid}")]
    public async Task<ActionResult<MerchantResponse>> Get(Guid id, CancellationToken ct)
    {
        var merchant = await db.Merchants.AsNoTracking().FirstOrDefaultAsync(m => m.Id == id, ct)
            ?? throw new NotFoundException("Merchant not found");
        return Ok(merchant.ToDto());
    }    

    [HttpPost]
    public async Task<ActionResult<MerchantResponse>> Create(MerchantRequest request, CancellationToken ct)
    {
        var email = request.Email.Trim().ToLowerInvariant();
        if (await db.Merchants.AnyAsync(m => m.Email == email, ct))
            throw new ConflictException("A merchant with this email already exists");

        var merchant = new Merchant { Name = request.Name.Trim(), Email = email };
        merchant.Wallet = new Wallet { MerchantId = merchant.Id }; // every merchant gets one NGN wallet
        db.Merchants.Add(merchant);
        audit.Add(Actor, "MerchantCreated", nameof(Merchant), merchant.Id.ToString());
        await db.SaveChangesAsync(ct);

        logger.LogInformation("Merchant {MerchantId} created", merchant.Id);
        return CreatedAtAction(nameof(Get), new { id = merchant.Id }, merchant.ToDto());
    }
    

    }
}
