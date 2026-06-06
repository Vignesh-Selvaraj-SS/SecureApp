using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SecureApp.API.Models;
using SecureApp.Application.Auth.Commands.Login;
using SecureApp.Application.Auth.Commands.Register;
using SecureApp.Application.Auth.Commands.RefreshToken;
using SecureApp.Application.Auth.Commands.RevokeToken;
using SecureApp.Application.Auth.Queries.GetCurrentUser;
using SecureApp.Application.Users.Common;
using SecureApp.Application.Auth.Common;

namespace SecureApp.API.Controllers;

public class AuthController : ApiControllerBase
{
    [HttpPost("register")]
    public async Task<ActionResult<ApiResponse<AuthResponseDto>>> Register(RegisterCommand command)
    {
        var result = await Mediator.Send(command);
        return CreatedAtAction(nameof(GetMe), null, ApiResponse<AuthResponseDto>.CreateSuccess(result, "Registration successful.", 201));
    }

    [HttpPost("login")]
    public async Task<ActionResult<ApiResponse<AuthResponseDto>>> Login(LoginCommand command)
    {
        var result = await Mediator.Send(command);
        return Ok(ApiResponse<AuthResponseDto>.CreateSuccess(result, "Login successful."));
    }

    [HttpPost("refresh")]
    public async Task<ActionResult<ApiResponse<AuthResponseDto>>> Refresh(RefreshTokenCommand command)
    {
        var result = await Mediator.Send(command);
        return Ok(ApiResponse<AuthResponseDto>.CreateSuccess(result, "Token refreshed successfully."));
    }

    [Authorize]
    [HttpPost("revoke")]
    public async Task<ActionResult<ApiResponse<bool>>> Revoke([FromBody] string refreshToken)
    {
        var command = new RevokeTokenCommand { RefreshToken = refreshToken };
        var result = await Mediator.Send(command);
        return Ok(ApiResponse<bool>.CreateSuccess(result, "Token revoked successfully."));
    }

    [Authorize]
    [HttpGet("me")]
    public async Task<ActionResult<ApiResponse<UserDto>>> GetMe()
    {
        var result = await Mediator.Send(new GetCurrentUserQuery());
        return Ok(ApiResponse<UserDto>.CreateSuccess(result, "User profile retrieved successfully."));
    }
}
