using KoloPayoutService.Data;
using KoloPayoutService.Contracts;
using KoloPayoutService.Dtos;
using KoloPayoutService.Exceptions;
using Microsoft.EntityFrameworkCore;
using KoloPayoutService.Models;

namespace KoloPayoutService.Services;

public class MerchantService(AppDbContext db, AuditService audit, ILogger<MerchantService> logger) : IMerchantService
{
   
    public async Task<MerchantResponse> CreateAsync(MerchantRequest request, string actor, CancellationToken ct)
    {
        var email = request.Email.Trim().ToLowerInvariant();
        if (await db.Merchants.AnyAsync(m => m.Email == email, ct))
            throw new ConflictException("A merchant with this email already exists");
        
        var passwordHash = BCrypt.Net.BCrypt.HashPassword(request.Password);

        var merchant = new Merchant { Name = request.Name.Trim(), Email = email, PasswordHash = passwordHash };
        merchant.Wallet = new Wallet { MerchantId = merchant.Id };
        db.Merchants.Add(merchant);
        audit.Add(actor, "MerchantCreated", nameof(Merchant), merchant.Id.ToString());
        await db.SaveChangesAsync(ct);

        logger.LogInformation("Merchant {MerchantId} created", merchant.Id);
        return merchant.ToDto();
    }

    public async Task<MerchantResponse> GetAsync(Guid id, CancellationToken ct)
    {
        var merchant = await db.Merchants.AsNoTracking()
            .FirstOrDefaultAsync(m => m.Id == id, ct);
        if (merchant is null) throw new NotFoundException("Merchant not found");
        return merchant.ToDto();
    }
}
