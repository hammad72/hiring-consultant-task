using Application.Common;
using Application.DTOs;
using Application.Interfaces;
using Domain.Entities;
using Microsoft.AspNetCore.Identity;

namespace UserMgmt.Application.Services;

public sealed class UserService : IUserService
{
    private readonly IUserRepository _repo;
    private readonly IPasswordHasher<User> _hasher;

    public UserService(IUserRepository repo, IPasswordHasher<User> hasher)
    {
        _repo = repo;
        _hasher = hasher;
    }

    public async Task<UserDto> CreateAsync(CreateUserDto dto, CancellationToken ct)
    {
        if (await _repo.EmailExistsAsync(dto.email, excludeId: null, ct))
            throw new ConflictException("Email already in use.");

        // create + hash password
        var temp = User.Create(dto.name, dto.email, passwordHash: string.Empty);
        var hash = _hasher.HashPassword(temp, dto.password);
        temp.SetPasswordHash(hash);

        await _repo.AddAsync(temp, ct);
        return toDto(temp);
    }

    public async Task<PagedResult<UserDto>> GetAllAsync(int page, int pageSize, CancellationToken ct)
    {
        (var items, var total) = await _repo.GetPagedAsync(page, pageSize, ct);
        return new PagedResult<UserDto>
        {
            page = page,
            page_size = pageSize,
            total_count = total,
            items = items.Select(toDto).ToList()
        };
    }

    public async Task<UserDto> GetByIdAsync(int id, CancellationToken ct)
    {
        var user = await _repo.GetByIdAsync(id, ct) ??
                   throw new NotFoundException("User not found.");
        return toDto(user);
    }

    public async Task<UserDto> UpdateAsync(int id, UpdateUserDto dto, CancellationToken ct)
    {
        var user = await _repo.GetByIdAsync(id, ct) ??
                   throw new NotFoundException("User not found.");

        if (await _repo.EmailExistsAsync(dto.email, excludeId: id, ct))
            throw new ConflictException("Email already in use.");

        user.Update(dto.name, dto.email);
        await _repo.UpdateAsync(user, ct);
        return toDto(user);
    }

    public async Task DeleteAsync(int id, CancellationToken ct)
    {
        var user = await _repo.GetByIdAsync(id, ct) ??
                   throw new NotFoundException("User not found.");
        await _repo.DeleteAsync(user, ct);
    }

    private static UserDto toDto(User u) => new()
    {
        id = u.id,
        name = u.name,
        email = u.email,
        created_at = u.created_at,
        updated_at = u.updated_at
    };
}
