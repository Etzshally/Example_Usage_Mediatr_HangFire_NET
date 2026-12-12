using MediatR;
using MH.Data;
using MH.Enums;
using MH.Features.Users.Commands;
using MH.Features.Users.Queries;
using MH.Models;
using Microsoft.AspNetCore.Mvc;

namespace MH.Controllers;

[ApiController]
[Route("api/[controller]")]
public class UserController(ISender sender) : ControllerBase
{
    // POST /api/User
    [HttpPost(Name = "CreateUser")]
    public async Task<ActionResult<User>> Create(
        [FromBody] CreateUserRequest request,
        CancellationToken cancellationToken)
    {
        if (request.UserRole is not null && !Enum.IsDefined(request.UserRole.Value))
        {
            return BadRequest("Invalid user role.");
        }

        try
        {
            var command = new CreateUserCommand(
                request.Name,
                request.Age,
                request.Email,
                request.IsActive ?? false,
                request.UserRole ?? UserRole.User
            );
            var user = await sender.Send(command, cancellationToken);
            return CreatedAtAction(nameof(GetByIdOrEmail), new { id = user.Id }, user);
        }
        catch (InvalidOperationException ex)
        {
            return Conflict(ex.Message);
        }
    }

    // GET /api/User
    [HttpGet(Name = "GetUsers")]
    public async Task<ActionResult<IEnumerable<User>>> GetAll(CancellationToken cancellationToken)
    {
        var users = await sender.Send(new GetAllUsersQuery(), cancellationToken);
        return Ok(users);
    }

    // GET /api/User/lookup?id=<guid>  OR  GET /api/User/lookup?email=user@example.com
   [HttpGet("lookup", Name = "GetUserByIdOrEmail")]
    public async Task<ActionResult<User>> GetByIdOrEmail(
        [FromQuery] Guid? id,
        [FromQuery] string? email,
        CancellationToken cancellationToken)
    {
        if (id is null && string.IsNullOrWhiteSpace(email))
        {
            return BadRequest("Provide either 'id' or 'email' query parameter.");
        }

        if (id == Guid.Empty)
        {
            return BadRequest("'id' cannot be an empty GUID.");
        }

        var user = await sender.Send(new GetUserByIdOrEmailQuery(id, email), cancellationToken);
        return user is null ? NotFound() : Ok(user);
    }
}

public sealed record CreateUserRequest(
    string Name,
    int Age,
    string Email,
    bool? IsActive = false,
    UserRole? UserRole = null);