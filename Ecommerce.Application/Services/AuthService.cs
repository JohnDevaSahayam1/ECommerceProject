using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AutoMapper;
using Ecommerce.Application.DTOs;
using Ecommerce.Application.Interfaces;
using Ecommerce.Domain.Entities;
using Ecommerce.Domain.Enums;
using Ecommerce.Domain.Interfaces;

namespace Ecommerce.Application.Services
{
    public class AuthService : IAuthService
    {
        private readonly IUserRepository _repo;
        private readonly IUnitOfWork _uow;
        private readonly IPasswordHasher _hasher;
        private readonly IEncryptionService _crypto;
        private readonly IMapper _mapper;

        public AuthService(IUserRepository repo, IUnitOfWork uow, IPasswordHasher hasher, IEncryptionService crypto, IMapper mapper)
        {
            _repo = repo; _uow = uow; _hasher = hasher; _crypto = crypto; _mapper = mapper;
        }

        public async Task<(bool ok, string[] errors, UserDto? user)> RegisterAsync(RegisterDto dto, CancellationToken ct = default)
        {
            var existing = await _repo.GetByUsernameAsync(dto.Username, ct);
            if (existing != null)
                return (false, new[] { "Username already exists." }, null);

            var (hash, salt) = _hasher.Hash(dto.Password);
            var role = Enum.TryParse<UserRole>(dto.Role, true, out var r) ? r : UserRole.Customer;

            var user = new User
            {
                Username = dto.Username,
                PasswordHash = hash,
                PasswordSalt = salt,
                Role = role,
                EmailEncrypted = _crypto.Encrypt(dto.Email),
                FullNameEncrypted = _crypto.Encrypt(dto.FullName),
                Registration = new Registration { IpAddress = dto.IpAddress }
            };

            await _repo.AddAsync(user, ct);
            await _uow.SaveChangesAsync(ct);

            var result = _mapper.Map<UserDto>(user);
            result.Email = dto.Email;
            result.FullName = dto.FullName;
            result.Role = role.ToString();
            return (true, Array.Empty<string>(), result);
        }

        public async Task<(bool ok, string? error, UserDto? user)> LoginAsync(LoginDto dto, CancellationToken ct = default)
        {
            var user = await _repo.GetByUsernameAsync(dto.Username, ct);
            bool success = user != null && _hasher.Verify(dto.Password, user!.PasswordHash, user.PasswordSalt) && user.IsActive;

            await _repo.AddLoginAuditAsync(new LoginAudit
            {
                UserId = user?.Id ?? Guid.Empty,
                Success = success,
                IpAddress = dto.IpAddress
            }, ct);
            await _uow.SaveChangesAsync(ct);

            if (!success) return (false, "Invalid username or password.", null);

            var outDto = _mapper.Map<UserDto>(user!);
            outDto.Email = _crypto.Decrypt(user!.EmailEncrypted);
            outDto.FullName = _crypto.Decrypt(user.FullNameEncrypted);
            outDto.Role = user.Role.ToString();
            return (true, null, outDto);
        }
    }
}
