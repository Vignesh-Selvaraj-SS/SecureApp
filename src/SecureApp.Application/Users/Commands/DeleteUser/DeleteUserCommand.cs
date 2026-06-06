using System;
using MediatR;

namespace SecureApp.Application.Users.Commands.DeleteUser;

public class DeleteUserCommand : IRequest<bool>
{
    public Guid Id { get; set; }
}
