using System.Threading;
using System.Threading.Tasks;
using MediatR;
using SecureApp.Application.Auth.Queries.GetCurrentUser;
using SecureApp.Application.Users.Common;

namespace SecureApp.Application.Users.Queries.GetUserProfile;

public class GetUserProfileQueryHandler : IRequestHandler<GetUserProfileQuery, UserDto>
{
    private readonly ISender _mediator;

    public GetUserProfileQueryHandler(ISender mediator)
    {
        _mediator = mediator;
    }

    public async Task<UserDto> Handle(GetUserProfileQuery request, CancellationToken cancellationToken)
    {
        return await _mediator.Send(new GetCurrentUserQuery(), cancellationToken);
    }
}
