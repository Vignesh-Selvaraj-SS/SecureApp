using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using AutoMapper;
using MediatR;
using Microsoft.EntityFrameworkCore;
using SecureApp.Application.Common.Interfaces;
using SecureApp.Application.Common.Models;
using SecureApp.Application.Users.Common;
using SecureApp.Domain.Entities;

namespace SecureApp.Application.Users.Queries.GetAllUsers;

public class GetAllUsersQueryHandler : IRequestHandler<GetAllUsersQuery, PaginatedList<UserDto>>
{
    private readonly IApplicationDbContext _context;
    private readonly IMapper _mapper;

    public GetAllUsersQueryHandler(IApplicationDbContext context, IMapper mapper)
    {
        _context = context;
        _mapper = mapper;
    }

    public async Task<PaginatedList<UserDto>> Handle(GetAllUsersQuery request, CancellationToken cancellationToken)
    {
        var query = _context.Users
            .Include(u => u.Roles)
            .Where(u => !u.IsDeleted);

        // Apply Search Filter
        if (!string.IsNullOrWhiteSpace(request.SearchTerm))
        {
            var term = request.SearchTerm.ToLower();
            query = query.Where(u =>
                u.Email.ToLower().Contains(term) ||
                u.FirstName.ToLower().Contains(term) ||
                u.LastName.ToLower().Contains(term));
        }

        // Apply Role Filter
        if (!string.IsNullOrWhiteSpace(request.RoleName))
        {
            var role = request.RoleName.ToLower();
            query = query.Where(u => u.Roles.Any(r => r.Name.ToLower() == role));
        }

        // Order
        query = query.OrderByDescending(u => u.CreatedAt);

        // Get Paginated List of Entities
        var pagedEntities = await PaginatedList<User>.CreateAsync(query, request.PageNumber, request.PageSize, cancellationToken);

        // Map Entities to DTOs
        var dtos = _mapper.Map<List<UserDto>>(pagedEntities.Items);

        // Return Paginated List of DTOs
        return new PaginatedList<UserDto>(dtos, pagedEntities.TotalCount, pagedEntities.PageNumber, request.PageSize);
    }
}
