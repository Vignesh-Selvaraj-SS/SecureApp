using System;
using MediatR;

namespace SecureApp.Application.Users.Commands.AssignRole;

public class AssignRoleCommand : IRequest<bool>
{
    public Guid UserId { get; set; }
    public string RoleName { get; set; } = string.Empty;
}
