using Lokivo.Application.Features.Users.Dtos;

namespace Lokivo.Application.Abstractions;

public interface IIdentityService
{
    Task InitializeOrganizationAsync(Guid userId, Guid organizationId, CancellationToken ct);
    Task<CurrentUserOrganizationDto?> GetOrganizationAsync(Guid userId, CancellationToken ct);

    Task<IdentityOperationResult> CreateUserAsync(string email, string password);

    Task<IdentityOperationResult> LoginAsync(string email, string password);

    Task<IList<string>> GetUserRolesAsync(Guid userId);

    Task<IdentityUserDto> GetUserAsync(Guid userId);

    Task<IdentityUserDto> GetCurrentUserAsync();
}
