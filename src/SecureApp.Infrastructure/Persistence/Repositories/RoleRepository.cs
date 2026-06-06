using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using SecureApp.Application.Common.Interfaces;
using SecureApp.Domain.Entities;

namespace SecureApp.Infrastructure.Persistence.Repositories;

public class RoleRepository : IRoleRepository
{
    private readonly IApplicationDbContext _context;

    public RoleRepository(IApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<Role?> GetByNameAsync(string roleName, CancellationToken cancellationToken = default)
    {
        return await _context.Roles
            .FirstOrDefaultAsync(r => r.Name.ToLower() == roleName.ToLower(), cancellationToken);
    }

    public Task<Role> AddAsync(Role role, CancellationToken cancellationToken = default)
    {
        _context.Roles.Add(role);
        return Task.FromResult(role);
    }
}
