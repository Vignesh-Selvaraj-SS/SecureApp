using MediatR;

namespace SecureApp.Application.Auth.Commands.RevokeToken;

public class RevokeTokenCommand : IRequest<bool>
{
    public string RefreshToken { get; set; } = string.Empty;
}
