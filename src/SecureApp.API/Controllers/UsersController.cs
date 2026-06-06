using System;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SecureApp.API.Models;
using SecureApp.Application.Common.Models;
using SecureApp.Application.Users.Common;
using SecureApp.Application.Users.Commands.CreateUser;
using SecureApp.Application.Users.Commands.UpdateUser;
using SecureApp.Application.Users.Commands.DeleteUser;
using SecureApp.Application.Users.Commands.AssignRole;
using SecureApp.Application.Users.Queries.GetAllUsers;
using SecureApp.Application.Users.Queries.GetUserById;
using SecureApp.Application.Users.Queries.GetUserProfile;

namespace SecureApp.API.Controllers;

[Authorize]
public class UsersController : ApiControllerBase
{
    [Authorize(Roles = "Admin,Manager")]
    [HttpGet]
    public async Task<ActionResult<ApiResponse<PaginatedList<UserDto>>>> GetAll([FromQuery] GetAllUsersQuery query)
    {
        var result = await Mediator.Send(query);
        return Ok(ApiResponse<PaginatedList<UserDto>>.CreateSuccess(result, "Users list retrieved successfully."));
    }

    [Authorize(Roles = "Admin,Manager")]
    [HttpGet("{id:guid}")]
    public async Task<ActionResult<ApiResponse<UserDto>>> GetById(Guid id)
    {
        var result = await Mediator.Send(new GetUserByIdQuery { Id = id });
        return Ok(ApiResponse<UserDto>.CreateSuccess(result, "User details retrieved successfully."));
    }

    [HttpGet("profile")]
    public async Task<ActionResult<ApiResponse<UserDto>>> GetProfile()
    {
        var result = await Mediator.Send(new GetUserProfileQuery());
        return Ok(ApiResponse<UserDto>.CreateSuccess(result, "User profile retrieved successfully."));
    }

    [Authorize(Roles = "Admin")]
    [HttpPost]
    public async Task<ActionResult<ApiResponse<Guid>>> Create(CreateUserCommand command)
    {
        var result = await Mediator.Send(command);
        return CreatedAtAction(nameof(GetById), new { id = result }, ApiResponse<Guid>.CreateSuccess(result, "User created successfully.", 201));
    }

    [Authorize(Roles = "Admin")]
    [HttpPut("{id:guid}")]
    public async Task<ActionResult<ApiResponse<bool>>> Update(Guid id, UpdateUserCommand command)
    {
        if (id != command.Id)
        {
            return BadRequest(ApiResponse<bool>.CreateFailure("ID in route doesn't match ID in body."));
        }

        var result = await Mediator.Send(command);
        return Ok(ApiResponse<bool>.CreateSuccess(result, "User updated successfully."));
    }

    [Authorize(Roles = "Admin")]
    [HttpDelete("{id:guid}")]
    public async Task<ActionResult<ApiResponse<bool>>> Delete(Guid id)
    {
        var result = await Mediator.Send(new DeleteUserCommand { Id = id });
        return Ok(ApiResponse<bool>.CreateSuccess(result, "User deleted successfully."));
    }

    [Authorize(Roles = "Admin")]
    [HttpPost("{id:guid}/roles")]
    public async Task<ActionResult<ApiResponse<bool>>> AssignRole(Guid id, [FromBody] string roleName)
    {
        var command = new AssignRoleCommand { UserId = id, RoleName = roleName };
        var result = await Mediator.Send(command);
        return Ok(ApiResponse<bool>.CreateSuccess(result, "Role assigned successfully."));
    }
}
