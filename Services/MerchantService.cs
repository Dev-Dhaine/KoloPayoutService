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

    public async Task<List<MerchantResponse>> ListAsync(CancellationToken ct)
    {
        var merchants = await db.Merchants.AsNoTracking().ToListAsync(ct);
        return merchants.Select(m => m.ToDto()).ToList();
    }

    public async Task<MerchantResponse> UpdateAsync(Guid id, MerchantRequest request, string actor, CancellationToken ct)
    {
        var merchant = await db.Merchants.FirstOrDefaultAsync(m => m.Id == id, ct);
        if (merchant is null) throw new NotFoundException("Merchant not found");

        merchant.Name = request.Name.Trim();
        if (!string.IsNullOrWhiteSpace(request.Password))
            merchant.PasswordHash = BCrypt.Net.BCrypt.HashPassword(request.Password);

        audit.Add(actor, "MerchantUpdated", nameof(Merchant), merchant.Id.ToString());
        await db.SaveChangesAsync(ct);

        logger.LogInformation("Merchant {MerchantId} updated", merchant.Id);
        return merchant.ToDto();
    }

    public async Task DeleteAsync(Guid id, string actor, CancellationToken ct)
    {
        var merchant = await db.Merchants.FirstOrDefaultAsync(m => m.Id == id, ct);
        if (merchant is null) throw new NotFoundException("Merchant not found");

        db.Merchants.Remove(merchant);
        audit.Add(actor, "MerchantDeleted", nameof(Merchant), merchant.Id.ToString());
        await db.SaveChangesAsync(ct);

        logger.LogInformation("Merchant {MerchantId} deleted", merchant.Id);
    }

    public async Task<MerchantResponse> AddBankAccountAsync(Guid merchantId, BankAccountRequest request, string actor, CancellationToken ct)
    {
        var merchant = await db.Merchants.Include(m => m.BankAccounts).FirstOrDefaultAsync(m => m.Id == merchantId, ct) ?? 
        throw new NotFoundException("Merchant not found");
        var bankAccount = new BankAccount
        {
            MerchantId = merchantId,
            AccountNumber = request.AccountNumber.Trim(),
            BankCode = request.BankCode.Trim(),
            AccountName = request.AccountName.Trim()
        };
        merchant.BankAccounts.Add(bankAccount);
        audit.Add(actor, "BankAccountAdded", nameof(BankAccount), bankAccount.Id.ToString());
        await db.SaveChangesAsync(ct);

        logger.LogInformation("Bank account {BankAccountId} added for merchant {MerchantId}", bankAccount.Id, merchant.Id);
        return merchant.ToDto();
    }
}
