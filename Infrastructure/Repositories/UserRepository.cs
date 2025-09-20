using Application.Interfaces;
using Domain.Entities;
using Infrastructure.Data;
using Microsoft.EntityFrameworkCore;


namespace UserMgmt.Infrastructure.Repositories;

public sealed class UserRepository : IUserRepository
{
    private readonly AppDbContext _db;
    public UserRepository(AppDbContext db) => _db = db;

    public async Task<User?> GetByIdAsync(int id, CancellationToken ct) =>
        await _db.Users.AsNoTracking().FirstOrDefaultAsync(u => u.id == id, ct);

    public async Task<User?> GetByEmailAsync(string email, CancellationToken ct) =>
        await _db.Users.AsNoTracking().FirstOrDefaultAsync(u => u.email == email, ct);

    public async Task<(IReadOnlyList<User> Items, long Total)> GetPagedAsync(int page, int pageSize, CancellationToken ct)
    {
        page = Math.Max(1, page);
        pageSize = Math.Clamp(pageSize, 1, 200);

        var query = _db.Users.AsNoTracking().OrderBy(u => u.created_at);
        var total = await query.LongCountAsync(ct);
        var items = await query.Skip((page - 1) * pageSize).Take(pageSize).ToListAsync(ct);

        return (items, total);
    }

    public async Task AddAsync(User user, CancellationToken ct)
    {
        _db.Users.Add(user);
        await _db.SaveChangesAsync(ct);
        _db.Entry(user).State = EntityState.Detached;
    }

    public async Task UpdateAsync(User user, CancellationToken ct)
    {
        _db.Users.Update(user);
        await _db.SaveChangesAsync(ct);
        _db.Entry(user).State = EntityState.Detached;
    }

    public async Task DeleteAsync(User user, CancellationToken ct)
    {
        _db.Users.Remove(user);
        await _db.SaveChangesAsync(ct);
    }

    public async Task<bool> EmailExistsAsync(string email, int? excludeId, CancellationToken ct)
    {
        var q = _db.Users.AsNoTracking().Where(u => u.email == email);
        if (excludeId.HasValue) q = q.Where(u => u.id != excludeId.Value);
        return await q.AnyAsync(ct);
    }
}
