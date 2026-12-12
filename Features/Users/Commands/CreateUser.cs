using Hangfire;
using MediatR;
using MH.Data;
using MH.Enums;
using MH.Models;
using MH.Services;
using Microsoft.EntityFrameworkCore;

namespace MH.Features.Users.Commands;

public sealed record CreateUserCommand(
     string Name,
    int Age,
    string Email,
    bool? IsActive = false,
    UserRole? UserRole = UserRole.User
) : IRequest<User>;

public sealed class CreateUserHandler(AppDbContext _db, IBackgroundJobClient backgroundJobClient) : IRequestHandler<CreateUserCommand, User>
{
    public async Task<User> Handle(CreateUserCommand request, CancellationToken cancellationToken)
    {
        var normalizedEmail = request.Email.Trim().ToLowerInvariant();

        var exists = await _db.Users.AnyAsync(u => u.Email.ToLower() == normalizedEmail, cancellationToken);

        if (exists)
        {
            throw new InvalidOperationException($"A user with email '{request.Email}' already exists.");
        }

        var user = new User
        {
            Id = Guid.NewGuid(),
            Name = request.Name.Trim(),
            Age = request.Age,
            Email = request.Email.Trim(),
            IsActive = request.IsActive ?? false,
            UserRole = request.UserRole ?? UserRole.User
        };

        _db.Users.Add(user);
        await _db.SaveChangesAsync(cancellationToken);

        backgroundJobClient.Enqueue<UserBackgroundJobs>(
            job => job.SendWelcomeNotificationAsync(user.Id));
            
        return user;
    }
}