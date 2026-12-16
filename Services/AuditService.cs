using KoloPayoutService.Data;
using KoloPayoutService.Models;

namespace KoloPayoutService.Services;

public class AuditService(AppDbContext db)
{
    public void Add(string actor, string action, string entityType, string entityId, string? details = null)
    {
        db.AuditLogs.Add(new AuditLog
        {
            Actor = actor,
            Action = action,
            EntityType = entityType,
            EntityId = entityId,
            Details = details,
        });
    }
}
