using Application.DTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Interfaces
{

    public interface IUserService
    {
        Task<UserDto> CreateAsync(CreateUserDto dto, CancellationToken ct);
        Task<PagedResult<UserDto>> GetAllAsync(int page, int pageSize, CancellationToken ct);
        Task<UserDto> GetByIdAsync(int id, CancellationToken ct);
        Task<UserDto> UpdateAsync(int id, UpdateUserDto dto, CancellationToken ct);
        Task DeleteAsync(int id, CancellationToken ct);
    }
}
