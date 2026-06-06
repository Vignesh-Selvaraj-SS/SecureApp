using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using MediatR;
using Microsoft.EntityFrameworkCore;
using SecureApp.Application.Common.Exceptions;
using SecureApp.Application.Common.Interfaces;
using SecureApp.Domain.Entities;
using SecureApp.Domain.Enums;

namespace SecureApp.Application.Users.Commands.UpdateUser;

public class UpdateUserCommandHandler : IRequestHandler<UpdateUserCommand, bool>
{
    private readonly IApplicationDbContext _context;

    public UpdateUserCommandHandler(IApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<bool> Handle(UpdateUserCommand request, CancellationToken cancellationToken)
    {
        var user = await _context.Users
            .Include(u => u.Roles)
            .FirstOrDefaultAsync(u => u.Id == request.Id && !u.IsDeleted, cancellationToken);

        if (user == null)
        {
            throw new NotFoundException("User", request.Id);
        }

        Enum.TryParse<UserStatus>(request.Status, true, out var parsedStatus);

        user.Email = request.Email;
        user.FirstName = request.FirstName;
        user.LastName = request.LastName;
        user.PhoneNumber = request.PhoneNumber;
        user.AvatarUrl = request.AvatarUrl;
        user.Status = parsedStatus;
        user.UpdatedAt = DateTime.UtcNow;

        // Reset roles and load new ones
        user.Roles.Clear();

        foreach (var roleName in request.Roles)
        {
            var role = await _context.Roles
                .FirstOrDefaultAsync(r => r.Name.ToLower() == roleName.ToLower(), cancellationToken);

            if (role == null)
            {
                role = new Role
                {
                    Name = roleName,
                    Description = $"Role dynamically created for user allocation: {roleName}"
                };
                _context.Roles.Add(role);
            }

            user.Roles.Add(role);
        }

        await _context.SaveChangesAsync(cancellationToken);
        return true;
    }
}
