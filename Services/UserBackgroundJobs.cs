using MH.Data;
using Microsoft.EntityFrameworkCore;

namespace MH.Services;

public sealed class UserBackgroundJobs(AppDbContext db, ILogger<UserBackgroundJobs> logger)
{
    public async Task SendWelcomeNotificationAsync(Guid userId)
    {
        var user = await db.Users
            .AsNoTracking()
            .FirstOrDefaultAsync(u => u.Id == userId);

        if (user is null)
        {
            logger.LogWarning("Welcome email skipped: user {UserId} not found.", userId);
            return;
        }

        logger.LogInformation(
            "Starting welcome email to {Email} ({Id})...",
            user.Email,
            user.Id);

        // Simulate 4 seconds of email provider / SMTP delay
        await Task.Delay(TimeSpan.FromSeconds(4));

        logger.LogInformation(
            "Finished sending welcome email to {Email} ({Id}).",
            user.Email,
            user.Id);
    }

    public async Task DeactivateInactiveUsersAsync()
    {
        var count = await db.Users
            .Where(u => !u.IsActive)
            .CountAsync();

        logger.LogInformation("Found {Count} inactive users during scheduled check", count);
    }
}