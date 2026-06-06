using System;
using MediatR;
using SecureApp.Application.Users.Common;

namespace SecureApp.Application.Users.Queries.GetUserById;

public class GetUserByIdQuery : IRequest<UserDto>
{
    public Guid Id { get; set; }
}
