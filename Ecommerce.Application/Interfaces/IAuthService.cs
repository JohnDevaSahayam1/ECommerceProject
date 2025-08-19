using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Ecommerce.Application.DTOs;

namespace Ecommerce.Application.Interfaces
{
    public interface IAuthService
    {
        Task<(bool ok, string[] errors, UserDto? user)> RegisterAsync(RegisterDto dto, CancellationToken ct = default);
        Task<(bool ok, string? error, UserDto? user)> LoginAsync(LoginDto dto, CancellationToken ct = default);
    }
}
