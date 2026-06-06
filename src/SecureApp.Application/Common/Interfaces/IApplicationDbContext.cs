using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using SecureApp.Domain.Entities;

namespace SecureApp.Application.Common.Interfaces;

public interface IApplicationDbContext
{
    DbSet<User> Users { get; }
    DbSet<Role> Roles { get; }
    DbSet<RefreshToken> RefreshTokens { get; }

    Task<int> SaveChangesAsync(CancellationToken cancellationToken);
}
