using MediatR;
using MH.Data;
using MH.Models;
using Microsoft.EntityFrameworkCore;

namespace MH.Features.Users.Queries;

public sealed record GetAllUsersQuery : IRequest<IReadOnlyList<User>>;

public sealed class GetAllUsersHandler(AppDbContext _db) : IRequestHandler<GetAllUsersQuery, IReadOnlyList<User>>
{
    public async Task<IReadOnlyList<User>> Handle(
        GetAllUsersQuery request,
        CancellationToken cancellationToken
    )
    {
        return await _db.Users.AsNoTracking().ToListAsync(cancellationToken);
    }
}