using MediatR;
using SecureApp.Application.Users.Common;

namespace SecureApp.Application.Users.Queries.GetUserProfile;

public class GetUserProfileQuery : IRequest<UserDto>
{
}
