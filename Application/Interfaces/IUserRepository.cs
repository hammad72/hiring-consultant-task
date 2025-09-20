using Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Interfaces
{

    public interface IUserRepository
    {
        Task<User?> GetByIdAsync(int id, CancellationToken ct);
        Task<User?> GetByEmailAsync(string email, CancellationToken ct);
        Task<(IReadOnlyList<User> Items, long Total)> GetPagedAsync(int page, int pageSize, CancellationToken ct);
        Task AddAsync(User user, CancellationToken ct);
        Task UpdateAsync(User user, CancellationToken ct);
        Task DeleteAsync(User user, CancellationToken ct);
        Task<bool> EmailExistsAsync(string email, int? excludeId, CancellationToken ct);
    }
}
