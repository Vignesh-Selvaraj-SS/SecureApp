using System;
using System.Threading;
using System.Threading.Tasks;
using MediatR;
using SecureApp.Application.Common.Interfaces;
using SecureApp.Domain.Entities;
using SecureApp.Domain.Enums;

namespace SecureApp.Application.Users.Commands.CreateUser;

public class CreateUserCommandHandler : IRequestHandler<CreateUserCommand, Guid>
{
    private readonly IApplicationDbContext _context;
    private readonly IUserRepository _userRepository;
    private readonly IRoleRepository _roleRepository;
    private readonly IPasswordHasher _passwordHasher;

    public CreateUserCommandHandler(IApplicationDbContext context, IUserRepository userRepository, IRoleRepository roleRepository, IPasswordHasher passwordHasher)
    {
        _context = context;
        _userRepository = userRepository;
        _roleRepository = roleRepository;
        _passwordHasher = passwordHasher;
    }

    public async Task<Guid> Handle(CreateUserCommand request, CancellationToken cancellationToken)
    {
        var passwordHash = _passwordHasher.HashPassword(request.Password);
        Enum.TryParse<UserStatus>(request.Status, true, out var parsedStatus);

        var user = new User
        {
            Email = request.Email,
            PasswordHash = passwordHash,
            FirstName = request.FirstName,
            LastName = request.LastName,
            PhoneNumber = request.PhoneNumber,
            AvatarUrl = request.AvatarUrl,
            Status = parsedStatus,
            CreatedAt = DateTime.UtcNow
        };

        // Load roles and attach them
        foreach (var roleName in request.Roles)
        {
            var role = await _roleRepository.GetByNameAsync(roleName, cancellationToken);

            if (role == null)
            {
                role = new Role
                {
                    Name = roleName,
                    Description = $"Role dynamically created for user allocation: {roleName}"
                };
                await _roleRepository.AddAsync(role, cancellationToken);
            }

            user.Roles.Add(role);
        }

        await _userRepository.AddAsync(user, cancellationToken);
        await _context.SaveChangesAsync(cancellationToken);

        return user.Id;
    }
}
