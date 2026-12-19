namespace Lokivo.Application.Abstractions;

public interface IIdentityService
{
    Task<IdentityOperationResult> CreateUserAsync(string email, string password);

    Task<IdentityOperationResult> LoginAsync(string email, string password);

    Task<IList<string>> GetUserRolesAsync(Guid userId);

    Task<IdentityUserDto> GetUserAsync(Guid userId);

    Task<IdentityUserDto> GetCurrentUserAsync();
}