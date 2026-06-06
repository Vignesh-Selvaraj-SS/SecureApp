using System.Threading;
using System.Threading.Tasks;
using SecureApp.Domain.Entities;

namespace SecureApp.Application.Common.Interfaces;

public interface IRoleRepository
{
    Task<Role?> GetByNameAsync(string roleName, CancellationToken cancellationToken = default);
    Task<Role> AddAsync(Role role, CancellationToken cancellationToken = default);
}
