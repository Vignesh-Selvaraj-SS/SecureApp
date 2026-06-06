using MediatR;
using SecureApp.Application.Common.Models;
using SecureApp.Application.Users.Common;

namespace SecureApp.Application.Users.Queries.GetAllUsers;

public class GetAllUsersQuery : IRequest<PaginatedList<UserDto>>
{
    public string? SearchTerm { get; set; }
    public string? RoleName { get; set; }
    public int PageNumber { get; set; } = 1;
    public int PageSize { get; set; } = 10;
}
