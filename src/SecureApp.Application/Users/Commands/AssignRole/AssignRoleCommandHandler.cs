using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using MediatR;
using Microsoft.EntityFrameworkCore;
using SecureApp.Application.Common.Exceptions;
using SecureApp.Application.Common.Interfaces;
using SecureApp.Domain.Entities;

namespace SecureApp.Application.Users.Commands.AssignRole;

public class AssignRoleCommandHandler : IRequestHandler<AssignRoleCommand, bool>
{
    private readonly IApplicationDbContext _context;

    public AssignRoleCommandHandler(IApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<bool> Handle(AssignRoleCommand request, CancellationToken cancellationToken)
    {
        var user = await _context.Users
            .Include(u => u.Roles)
            .FirstOrDefaultAsync(u => u.Id == request.UserId && !u.IsDeleted, cancellationToken);

        if (user == null)
        {
            throw new NotFoundException("User", request.UserId);
        }

        var alreadyHasRole = user.Roles.Any(r => r.Name.ToLower() == request.RoleName.ToLower());
        if (!alreadyHasRole)
        {
            var role = await _context.Roles
                .FirstOrDefaultAsync(r => r.Name.ToLower() == request.RoleName.ToLower(), cancellationToken);

            if (role == null)
            {
                role = new Role
                {
                    Name = request.RoleName,
                    Description = $"Role dynamically created for user allocation: {request.RoleName}"
                };
                _context.Roles.Add(role);
            }

            user.Roles.Add(role);
            await _context.SaveChangesAsync(cancellationToken);
        }

        return true;
    }
}
