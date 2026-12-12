namespace MH.Features.Users.Queries;

using Hangfire;
using MediatR;
using MH.Data;
using MH.Models;
using MH.Services;
using Microsoft.EntityFrameworkCore;
public sealed record GetUserByIdOrEmailQuery(Guid? Id, string? Email) : IRequest<User?>;

public sealed class GetUserByIdOrEmailHandler(AppDbContext db, IBackgroundJobClient backgroundJobClient)
    : IRequestHandler<GetUserByIdOrEmailQuery, User?>
{
    public async Task<User?> Handle(
        GetUserByIdOrEmailQuery request,
        CancellationToken cancellationToken)
    {
        User? user = null;
        if (request.Id is not null)
        {
            user = await db.Users
                .AsNoTracking()
                .FirstOrDefaultAsync(u => u.Id == request.Id.Value, cancellationToken);
        }

        else if (!string.IsNullOrWhiteSpace(request.Email))
        {
            var normalizedEmail = request.Email.Trim().ToLowerInvariant();
            user = await db.Users
                .AsNoTracking()
                .FirstOrDefaultAsync(u => u.Email.ToLower() == normalizedEmail, cancellationToken);
        }

        if (user is not null)
        {
            backgroundJobClient.Enqueue<UserBackgroundJobs>(
                job => job.SendWelcomeNotificationAsync(user.Id));
        }

        return null;
    }
}