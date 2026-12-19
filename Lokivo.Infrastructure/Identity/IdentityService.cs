using Lokivo.Application.Abstractions;
using Lokivo.Application.Common;
using Lokivo.Application.Exceptions;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;

namespace Lokivo.Infrastructure.Identity;

public class IdentityService : IIdentityService
{
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly SignInManager<ApplicationUser> _signInManager;
    private readonly IHttpContextAccessor _httpContextAccessor;

    public IdentityService(
        UserManager<ApplicationUser> userManager,
        SignInManager<ApplicationUser> signInManager,
        IHttpContextAccessor httpContextAccessor)
    {
        _userManager = userManager;
        _signInManager = signInManager;
        _httpContextAccessor = httpContextAccessor;
    }

    public async Task<IdentityOperationResult> CreateUserAsync(
        string email,
        string password)
    {
        var existingUser = await _userManager.FindByEmailAsync(email);

        if (existingUser is not null)
        {
            throw new ConflictException(
                $"Użytkownik o adresie e-mail {email} już istnieje.");
        }

        var user = new ApplicationUser
        {
            UserName = email,
            Email = email,
            CreatedAt = DateTime.UtcNow,
            EmailConfirmed = true
        };

        var result = await _userManager.CreateAsync(user, password);

        if (!result.Succeeded)
        {
            return new IdentityOperationResult(
                false,
                result.Errors.Select(error => error.Description).ToList(),
                null);
        }

        var roleResult = await _userManager.AddToRoleAsync(user, SystemRoles.User);

        if (!roleResult.Succeeded)
        {
            return new IdentityOperationResult(
                false,
                roleResult.Errors.Select(error => error.Description).ToList(),
                null);
        }

        return new IdentityOperationResult(true, new List<string>(), user.Id);
    }

    public async Task<IdentityOperationResult> LoginAsync(
        string email,
        string password)
    {
        const string errorMessage =
            "Nieprawidłowy adres e-mail lub hasło albo konto jest niedostępne.";

        var user = await _userManager.FindByEmailAsync(email);

        if (user is null)
        {
            return new IdentityOperationResult(
                false, new List<string> { errorMessage }, null);
        }

        var result = await _signInManager.CheckPasswordSignInAsync(
            user,
            password,
            lockoutOnFailure: true);

        if (!result.Succeeded)
        {
            return new IdentityOperationResult(
                false, new List<string> { errorMessage }, null);
        }

        return new IdentityOperationResult(true, new List<string>(), user.Id);
    }

    public async Task<IList<string>> GetUserRolesAsync(Guid userId)
    {
        var user = await FindRequiredUserAsync(userId);
        return await _userManager.GetRolesAsync(user);
    }

    public async Task<IdentityUserDto> GetUserAsync(Guid userId)
    {
        var user = await FindRequiredUserAsync(userId);
        return await BuildUserDtoAsync(user);
    }

    public async Task<IdentityUserDto> GetCurrentUserAsync()
    {
        var principal = _httpContextAccessor.HttpContext?.User;

        if (principal?.Identity?.IsAuthenticated != true)
        {
            throw new UnauthorizedAccessException("Użytkownik nie jest zalogowany.");
        }

        var user = await _userManager.GetUserAsync(principal)
            ?? throw new UnauthorizedAccessException(
                "Nie znaleziono zalogowanego użytkownika.");

        return await BuildUserDtoAsync(user);
    }

    private async Task<ApplicationUser> FindRequiredUserAsync(Guid userId)
    {
        return await _userManager.FindByIdAsync(userId.ToString())
            ?? throw new KeyNotFoundException("Nie znaleziono użytkownika.");
    }

    private async Task<IdentityUserDto> BuildUserDtoAsync(ApplicationUser user)
    {
        var email = user.Email
            ?? throw new InvalidOperationException("Konto nie ma adresu e-mail.");

        var roles = await _userManager.GetRolesAsync(user);

        return new IdentityUserDto(user.Id, email, roles.ToList());
    }
}