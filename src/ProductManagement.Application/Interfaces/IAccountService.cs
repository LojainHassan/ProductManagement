using ProductManagement.Application.DTOs;

namespace ProductManagement.Application.Interfaces;

public interface IAccountService
{
    Task<IdentityOperationResult> RegisterAsync(RegisterDto dto, CancellationToken cancellationToken = default);
    Task<ProfileDto?> GetProfileAsync(string userId, CancellationToken cancellationToken = default);
    Task<IdentityOperationResult> UpdateProfileAsync(string userId, UpdateProfileDto dto, CancellationToken cancellationToken = default);
    Task<IdentityOperationResult> ChangePasswordAsync(string userId, ChangePasswordDto dto, CancellationToken cancellationToken = default);
}
