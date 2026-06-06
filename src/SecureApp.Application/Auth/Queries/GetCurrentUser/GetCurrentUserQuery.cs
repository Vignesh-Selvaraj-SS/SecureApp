using MediatR;
using SecureApp.Application.Users.Common;

namespace SecureApp.Application.Auth.Queries.GetCurrentUser;

public class GetCurrentUserQuery : IRequest<UserDto>
{
}
